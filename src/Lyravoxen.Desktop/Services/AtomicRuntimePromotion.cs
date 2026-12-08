using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
namespace Lyravoxen.Services;
public static class AtomicRuntimePromotion
{
 public static void Promote(string stagingDirectory,string activeDirectory,string stagingManifestPath,string activeManifestPath,Action? validatePromotedRuntime=null)
 {
  var staging=Path.GetFullPath(stagingDirectory); var active=Path.GetFullPath(activeDirectory);
  var stagingManifest=Path.GetFullPath(stagingManifestPath); var activeManifest=Path.GetFullPath(activeManifestPath);
  var comparison=OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal;
  var parents = new[]
  {
   Path.GetDirectoryName(staging),
   Path.GetDirectoryName(active),
   Path.GetDirectoryName(stagingManifest),
   Path.GetDirectoryName(activeManifest)
  };
  var transactionParent = parents[0];
  if(string.IsNullOrWhiteSpace(transactionParent) ||
     parents.Any(parent => string.IsNullOrWhiteSpace(parent) || !string.Equals(transactionParent,parent,comparison)))
   throw new InvalidOperationException("Runtime staging/ativo e manifestos precisam estar no mesmo diretório para promoção atômica.");
  if(string.Equals(staging,active,comparison))
   throw new InvalidOperationException("Runtime staging e runtime ativo não podem ser o mesmo caminho.");
  if(string.Equals(stagingManifest,activeManifest,comparison))
   throw new InvalidOperationException("Manifesto staging e manifesto ativo não podem ser o mesmo caminho.");
  if(!Directory.Exists(staging)) throw new DirectoryNotFoundException("O runtime staging não existe.");
  if(!File.Exists(stagingManifest)) throw new FileNotFoundException("O manifesto staging não existe.",stagingManifest);
  var suffix=Guid.NewGuid().ToString("N"); var backupDirectory=active+".rollback-"+suffix; var backupManifest=activeManifest+".rollback-"+suffix;
  var movedActive=false; var movedManifest=false; var promotedRuntime=false; var promotedManifest=false;
  try
  {
   if(File.Exists(activeManifest)){File.Move(activeManifest,backupManifest);movedManifest=true;}
   if(Directory.Exists(active)){Directory.Move(active,backupDirectory);movedActive=true;}
   Directory.Move(staging,active); promotedRuntime=true;
   File.Move(stagingManifest,activeManifest); promotedManifest=true;
   validatePromotedRuntime?.Invoke();
  }
  catch(Exception promotionError)
  {
   var rollbackErrors=new List<Exception>();
   if(promotedManifest&&File.Exists(activeManifest)){try{File.Delete(activeManifest);}catch(Exception ex){rollbackErrors.Add(ex);}}
   if(promotedRuntime&&Directory.Exists(active)){try{Directory.Move(active,staging);}catch(Exception ex){rollbackErrors.Add(ex);}}
   if(movedActive&&Directory.Exists(backupDirectory)&&!Directory.Exists(active)){try{Directory.Move(backupDirectory,active);}catch(Exception ex){rollbackErrors.Add(ex);}}
   if(movedManifest&&File.Exists(backupManifest)&&!File.Exists(activeManifest)){try{File.Move(backupManifest,activeManifest);}catch(Exception ex){rollbackErrors.Add(ex);}}
   if(rollbackErrors.Count>0) throw new AggregateException("A promoção falhou e o rollback encontrou erros; preserve os diretórios .rollback-* para recuperação.",new[]{promotionError}.Concat(rollbackErrors));
   ExceptionDispatchInfo.Capture(promotionError).Throw(); throw;
  }
  // Rename the complete backup pair into a quarantine namespace before cleanup.
  // This keeps both original components recoverable if deletion fails midway.
  if(Directory.Exists(backupDirectory) && File.Exists(backupManifest))
  {
   var cleanupId=Guid.NewGuid().ToString("N");
   var cleanupDirectory=active+".cleanup-"+cleanupId;
   var cleanupManifest=activeManifest+".cleanup-"+cleanupId;
   var movedBackupDirectory=false;
   var movedBackupManifest=false;
   try
   {
    Directory.Move(backupDirectory,cleanupDirectory);
    movedBackupDirectory=true;
    File.Move(backupManifest,cleanupManifest);
    movedBackupManifest=true;
   }
   catch
   {
    // Restore names when pair-quarantine could not be completed.
    if(movedBackupManifest && File.Exists(cleanupManifest) && !File.Exists(backupManifest))
    {
     try { File.Move(cleanupManifest,backupManifest); } catch { }
    }
    if(movedBackupDirectory && Directory.Exists(cleanupDirectory) && !Directory.Exists(backupDirectory))
    {
     try { Directory.Move(cleanupDirectory,backupDirectory); } catch { }
    }
   }
   if(movedBackupDirectory && movedBackupManifest)
   {
    try { Directory.Delete(cleanupDirectory,true); } catch { }
    try { File.Delete(cleanupManifest); } catch { }
   }
  }
 }
    public static bool RecoverInterruptedPromotion(
        string activeDirectory,
        string activeManifestPath,
        Func<string, string, bool> isRecoverablePair,
        Func<bool> isActiveValid)
    {
        var active = Path.GetFullPath(activeDirectory);
        var activeManifest = Path.GetFullPath(activeManifestPath);
        var parent = Path.GetDirectoryName(active);
        var manifestParent = Path.GetDirectoryName(activeManifest);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (parent is null || !string.Equals(parent, manifestParent, comparison))
            throw new InvalidOperationException("Runtime e manifesto de recuperação precisam estar na mesma pasta.");
        if (!Directory.Exists(parent))
            return false;

        var activeName = Path.GetFileName(active);
        var manifestName = Path.GetFileName(activeManifest);
        var backupDirectories = Directory.GetDirectories(parent, activeName + ".rollback-*");
        var backupManifests = Directory.GetFiles(parent, manifestName + ".rollback-*");

        if (isActiveValid())
        {
            var cleaned = false;
            foreach (var backupDirectory in backupDirectories)
            {
                var suffix = Path.GetFileName(backupDirectory).Substring(activeName.Length + ".rollback-".Length);
                var backupManifest = activeManifest + ".rollback-" + suffix;
                if (!File.Exists(backupManifest))
                    continue;
                try
                {
                    Directory.Delete(backupDirectory, recursive: true);
                    File.Delete(backupManifest);
                    cleaned = true;
                }
                catch { }
            }
            return cleaned;
        }

        // Crash after the old manifest was moved but before the old runtime directory was moved.
        foreach (var backupManifest in backupManifests)
        {
            var backupManifestName = Path.GetFileName(backupManifest);
            var prefix = manifestName + ".rollback-";
            if (!backupManifestName.StartsWith(prefix, comparison))
                continue;
            var suffix = backupManifestName.Substring(prefix.Length);
            var backupDirectory = active + ".rollback-" + suffix;
            if (Directory.Exists(backupDirectory) || !Directory.Exists(active) || File.Exists(activeManifest))
                continue;
            if (!isRecoverablePair(active, backupManifest))
                continue;

            File.Move(backupManifest, activeManifest);
            if (isRecoverablePair(active, activeManifest))
                return true;
            File.Move(activeManifest, backupManifest);
        }

        // Crash after the old runtime/manifest pair was backed up, or after a new runtime
        // directory was promoted but before its manifest was committed.
        foreach (var backupDirectory in backupDirectories.OrderByDescending(Directory.GetLastWriteTimeUtc))
        {
            var suffix = Path.GetFileName(backupDirectory).Substring(activeName.Length + ".rollback-".Length);
            var backupManifest = activeManifest + ".rollback-" + suffix;
            if (!File.Exists(backupManifest) || !isRecoverablePair(backupDirectory, backupManifest))
                continue;

            var quarantineId = Guid.NewGuid().ToString("N");
            var quarantineDirectory = active + ".quarantine-" + quarantineId;
            var quarantineManifest = activeManifest + ".quarantine-" + quarantineId;
            var movedActive = false;
            var movedManifest = false;
            var restoredDirectory = false;
            var restoredManifest = false;
            try
            {
                if (Directory.Exists(active))
                {
                    Directory.Move(active, quarantineDirectory);
                    movedActive = true;
                }
                if (File.Exists(activeManifest))
                {
                    File.Move(activeManifest, quarantineManifest);
                    movedManifest = true;
                }

                Directory.Move(backupDirectory, active);
                restoredDirectory = true;
                File.Move(backupManifest, activeManifest);
                restoredManifest = true;

                if (!isRecoverablePair(active, activeManifest))
                    throw new InvalidDataException("O par runtime/manifesto restaurado não passou na validação.");
                return true;
            }
            catch (Exception recoveryError)
            {
                var rollbackErrors = new List<Exception>();
                if (restoredManifest && File.Exists(activeManifest))
                {
                    try { File.Move(activeManifest, backupManifest); } catch (Exception ex) { rollbackErrors.Add(ex); }
                }
                if (restoredDirectory && Directory.Exists(active))
                {
                    try { Directory.Move(active, backupDirectory); } catch (Exception ex) { rollbackErrors.Add(ex); }
                }
                if (movedActive && Directory.Exists(quarantineDirectory) && !Directory.Exists(active))
                {
                    try { Directory.Move(quarantineDirectory, active); } catch (Exception ex) { rollbackErrors.Add(ex); }
                }
                if (movedManifest && File.Exists(quarantineManifest) && !File.Exists(activeManifest))
                {
                    try { File.Move(quarantineManifest, activeManifest); } catch (Exception ex) { rollbackErrors.Add(ex); }
                }
                if (rollbackErrors.Count > 0)
                    throw new AggregateException("A recuperação falhou e o rollback encontrou erros; preserve os arquivos .rollback-* e .quarantine-*.", new[] { recoveryError }.Concat(rollbackErrors));
            }
        }

        // Incomplete backup pairs are intentionally preserved for manual recovery.
        return false;
    }

}
