using System.Security.Cryptography;
using System.Text;

namespace Lyravoxen.Services;

/// <summary>Groups related recordings before assigning evaluation partitions.</summary>
public static class EvaluationHoldoutPlanner
{
    public enum Partition { Training, Calibration, Holdout }
    public sealed record Unit(string RecordingId, string RecordingGroupId, string CompositionId,
        string ArrangementFamilyId, string? DerivedFromRecordingId = null);
    public sealed record Options(string Seed, int TrainingBasisPoints = 7000,
        int CalibrationBasisPoints = 1500, int HoldoutBasisPoints = 1500);
    public sealed record Assignment(Unit Unit, Partition Partition, string LeakageComponentId);
    public sealed record Result(bool Success, string ReasonCode,
        IReadOnlyList<Assignment> Assignments, string Fingerprint);

    public static Result Plan(IReadOnlyList<Unit>? units, Options? options)
    {
        if (units is null || units.Count == 0 || options is null ||
            string.IsNullOrWhiteSpace(options.Seed))
            return Failure("input_missing");
        if (options.TrainingBasisPoints < 1 || options.CalibrationBasisPoints < 1 ||
            options.HoldoutBasisPoints < 1 ||
            options.TrainingBasisPoints + options.CalibrationBasisPoints + options.HoldoutBasisPoints != 10000)
            return Failure("partition_ratios_invalid");
        if (units.Any(u => u is null || Blank(u.RecordingId) || Blank(u.RecordingGroupId) ||
            Blank(u.CompositionId) || Blank(u.ArrangementFamilyId)))
            return Failure("unit_identity_missing");
        if (units.Select(u => u.RecordingId).Distinct(StringComparer.Ordinal).Count() != units.Count)
            return Failure("recording_id_duplicated");

        var indexByRecording = units.Select((u, i) => (u.RecordingId, i))
            .ToDictionary(x => x.RecordingId, x => x.i, StringComparer.Ordinal);
        var parent = Enumerable.Range(0, units.Count).ToArray();
        int Find(int x) { while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; } return x; }
        void Union(int a, int b) { a = Find(a); b = Find(b); if (a != b) parent[Math.Max(a,b)] = Math.Min(a,b); }
        void JoinBy(Func<Unit,string> key)
        {
            foreach (var group in units.Select((u,i)=>(u,i)).GroupBy(x=>key(x.u),StringComparer.Ordinal))
            {
                var first = group.First().i;
                foreach (var item in group.Skip(1)) Union(first,item.i);
            }
        }
        JoinBy(u => "group:" + u.RecordingGroupId);
        JoinBy(u => "composition:" + u.CompositionId);
        JoinBy(u => "arrangement:" + u.ArrangementFamilyId);
        for (var i=0;i<units.Count;i++)
        {
            var derived = units[i].DerivedFromRecordingId;
            if (string.IsNullOrWhiteSpace(derived)) continue;
            if (!indexByRecording.TryGetValue(derived, out var sourceIndex))
                return Failure("derived_recording_not_found");
            Union(i, sourceIndex);
        }

        var components = Enumerable.Range(0,units.Count).GroupBy(Find)
            .Select(g => new { Root=g.Key, Id=g.Select(i=>units[i].RecordingId).OrderBy(x=>x,StringComparer.Ordinal).First(), Indices=g.ToArray() })
            .ToArray();
        var assignments = new Assignment[units.Count];
        foreach (var component in components)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(options.Seed + "|" + component.Id));
            var bucket = (int)(BitConverter.ToUInt32(bytes,0) % 10000);
            var partition = bucket < options.TrainingBasisPoints ? Partition.Training :
                bucket < options.TrainingBasisPoints + options.CalibrationBasisPoints ? Partition.Calibration : Partition.Holdout;
            foreach (var i in component.Indices)
                assignments[i] = new Assignment(units[i], partition, component.Id);
        }
        var canonical = string.Join("\n", assignments.OrderBy(a=>a.Unit.RecordingId,StringComparer.Ordinal)
            .Select(a=>$"{a.Unit.RecordingId}|{a.Partition}|{a.LeakageComponentId}"));
        var fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(options.Seed+"\n"+canonical))).ToLowerInvariant();
        return new Result(true,"split_created",Array.AsReadOnly(assignments),fingerprint);
    }

    public static (bool IsValid,string ReasonCode) Validate(Result? result)
    {
        if (result is null || !result.Success || result.Assignments.Count==0) return (false,"split_missing");
        if (result.Assignments.Any(a=>a is null || string.IsNullOrWhiteSpace(a.LeakageComponentId)))
            return (false,"component_identity_missing");
        if (result.Assignments.GroupBy(a=>a.LeakageComponentId,StringComparer.Ordinal)
            .Any(g=>g.Select(a=>a.Partition).Distinct().Count()!=1))
            return (false,"leakage_component_crosses_partitions");
        if (result.Assignments.Select(a=>a.Unit.RecordingId).Distinct(StringComparer.Ordinal).Count()!=result.Assignments.Count)
            return (false,"recording_id_duplicated");
        return (true,"split_valid");
    }
    private static bool Blank(string? value)=>string.IsNullOrWhiteSpace(value);
    private static Result Failure(string reason)=>new(false,reason,Array.Empty<Assignment>(),string.Empty);
}
