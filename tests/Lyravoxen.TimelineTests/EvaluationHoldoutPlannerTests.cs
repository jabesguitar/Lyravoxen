using Lyravoxen.Services;
public static class EvaluationHoldoutPlannerTests
{
 public static void Run()
 {
  var units=new[]{
   new EvaluationHoldoutPlanner.Unit("r1","group-1","composition-1","family-1"),
   new EvaluationHoldoutPlanner.Unit("r2","group-1","composition-2","family-2"),
   new EvaluationHoldoutPlanner.Unit("r3","group-3","composition-3","family-3"),
   new EvaluationHoldoutPlanner.Unit("r4","group-4","composition-4","family-4","r3")};
  var options=new EvaluationHoldoutPlanner.Options("fixed-seed",7000,1500,1500);
  var first=EvaluationHoldoutPlanner.Plan(units,options);
  var second=EvaluationHoldoutPlanner.Plan(units,options);
  Check(first.Success&&EvaluationHoldoutPlanner.Validate(first).IsValid,"14I.2 cria split válido");
  Check(first.Fingerprint==second.Fingerprint&&first.Assignments.Select(a=>a.Partition).SequenceEqual(second.Assignments.Select(a=>a.Partition)),"14I.2 split determinístico");
  Check(first.Assignments.Single(a=>a.Unit.RecordingId=="r1").LeakageComponentId==first.Assignments.Single(a=>a.Unit.RecordingId=="r2").LeakageComponentId,"14I.2 agrupa RecordingGroupId");
  Check(first.Assignments.Single(a=>a.Unit.RecordingId=="r3").LeakageComponentId==first.Assignments.Single(a=>a.Unit.RecordingId=="r4").LeakageComponentId,"14I.2 mantém derivado com origem");
  Check(EvaluationHoldoutPlanner.Plan(units,options with {TrainingBasisPoints=7000,CalibrationBasisPoints=1500,HoldoutBasisPoints=1000}).ReasonCode=="partition_ratios_invalid","14I.2 rejeita ratios inválidas");
  Check(EvaluationHoldoutPlanner.Plan(new[]{units[0],units[0] with {RecordingGroupId="other",CompositionId="other",ArrangementFamilyId="other"}},options).ReasonCode=="recording_id_duplicated","14I.2 rejeita gravação duplicada");
  Check(EvaluationHoldoutPlanner.Plan(new[]{new EvaluationHoldoutPlanner.Unit("r-missing","","composition","family")},options).ReasonCode=="unit_identity_missing","14I.2 rejeita identidade ausente");
  Check(EvaluationHoldoutPlanner.Plan(new[]{new EvaluationHoldoutPlanner.Unit("r-derived","group","composition","family","absent")},options).ReasonCode=="derived_recording_not_found","14I.2 rejeita parent ausente");
  var mixed=first with {Assignments=new[]{
   new EvaluationHoldoutPlanner.Assignment(units[0],EvaluationHoldoutPlanner.Partition.Training,"shared"),
   new EvaluationHoldoutPlanner.Assignment(units[1],EvaluationHoldoutPlanner.Partition.Holdout,"shared")}};
  Check(EvaluationHoldoutPlanner.Validate(mixed).ReasonCode=="leakage_component_crosses_partitions","14I.2 rejeita leakage entre partições");
  Check(EvaluationHoldoutPlanner.Plan(units,options with {Seed="another-seed"}).Fingerprint!=first.Fingerprint,"14I.2 fingerprint inclui seed");
 }
 private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
}
