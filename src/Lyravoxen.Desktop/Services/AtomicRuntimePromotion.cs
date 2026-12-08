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
  var stagingParent=Path.GetDirectoryName(staging); var activeParent=Path.GetDirectoryName(active);
  var comparison=OperatingSystem.IsWindows()?StringComparison.OrdinalIgnoreCase:StringComparison.Ordinal;
  if(!string.Equals(stagingParent,activeParent,comparison)) throw new InvalidOperationException("O runtime staging e o runtime ativo precisam estar na mesma pasta.");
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
  if(Directory.Exists(backupDirectory)){try{Directory.Delete(backupDirectory,true);}catch{}}
  if(File.Exists(backupManifest)){try{File.Delete(backupManifest);}catch{}}
 }
}
