using Lyravoxen.Services;
public static class AuthorizedCorpusManifestTests
{
 public static void Run()
 {
  var valid = new AuthorizedCorpusManifest.Manifest(AuthorizedCorpusManifest.CurrentSchemaVersion,"corpus-fixture","synchronization-evaluation",new[]{Asset()});
  Check(AuthorizedCorpusManifest.Validate(valid).IsValid,"14I.1 aceita manifesto autorizado");
  Check(AuthorizedCorpusManifest.Validate(valid with { SchemaVersion=99 }).ReasonCode=="schema_version_unsupported","14I.1 rejeita schema incompatível");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {AssetId="same"},Asset() with {AssetId="same"}} }).ReasonCode=="asset_identity_missing_or_duplicated","14I.1 rejeita IDs duplicados");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {Sha256="bad"}} }).ReasonCode=="sha256_invalid","14I.1 rejeita hash inválido");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {SourceUri="javascript:alert(1)"}} }).ReasonCode=="source_uri_invalid","14I.1 rejeita URI proibida");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {LicenseVerified=false}} }).ReasonCode=="license_not_verified","14I.1 bloqueia licença não verificada");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {ConsentVerified=false}} }).ReasonCode=="consent_not_verified","14I.1 bloqueia consentimento não verificado");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {PermittedUses=new[]{"training"}}} }).ReasonCode=="requested_use_not_permitted","14I.1 bloqueia uso não permitido");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {DurationSeconds=double.NaN}} }).ReasonCode=="audio_metadata_invalid","14I.1 rejeita duração não finita");
  Check(AuthorizedCorpusManifest.Validate(valid with { Assets=new[]{Asset() with {SampleRate=7000}} }).ReasonCode=="audio_metadata_invalid","14I.1 rejeita sample rate inválido");
  var gt=Asset() with {GroundTruth=new AuthorizedCorpusManifest.Annotation("annotator","reviewer","manual","1.0","seconds",false)};
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{gt}}).ReasonCode=="ground_truth_provenance_invalid","14I.1 exige revisão humana");
  var conflict=new[]{Asset() with {AssetId="a",RecordingGroupId="group-a"},Asset() with {AssetId="b",RecordingGroupId="group-b"}};
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=conflict}).ReasonCode=="duplicate_audio_hash_conflicting_lineage","14I.1 rejeita hash duplicado com linhagem conflitante");
  Check(AuthorizedCorpusManifest.Validate(null).ReasonCode=="manifest_missing_required_fields","14I.1 falha fechado sem manifesto");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=null!}).ReasonCode=="manifest_missing_required_fields","14K.1 rejeita lista de assets nula");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new AuthorizedCorpusManifest.Asset[]{null!}}).ReasonCode=="asset_missing","14K.1 rejeita asset nulo");
  Check(AuthorizedCorpusManifest.Validate(valid, null!).ReasonCode=="required_use_missing","14K.1 rejeita uso requerido nulo");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{Asset() with {Sha256=null!}}}).ReasonCode=="sha256_invalid","14K.1 rejeita SHA nulo sem exceção");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{Asset() with {SourceUri=null!}}}).ReasonCode=="source_uri_invalid","14K.1 rejeita URI nula sem exceção");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{Asset() with {RightsHolder=null!}}}).ReasonCode=="license_not_verified","14K.1 rejeita titular de direitos nulo");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{Asset() with {LicenseId=null!}}}).ReasonCode=="license_not_verified","14K.1 rejeita licença nula");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{Asset() with {ConsentReference=null!}}}).ReasonCode=="consent_not_verified","14K.1 rejeita referência de consentimento nula");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{Asset() with {PermittedUses=null!}}}).ReasonCode=="requested_use_not_permitted","14K.1 rejeita lista de usos nula");
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{Asset() with {PermittedUses=new string[]{null!}}}}).ReasonCode=="requested_use_not_permitted","14K.1 rejeita uso nulo na lista");
  var nullGroundTruth=Asset() with {GroundTruth=new AuthorizedCorpusManifest.Annotation(null!,"reviewer","manual","1.0","seconds",true)};
  Check(AuthorizedCorpusManifest.Validate(valid with {Assets=new[]{nullGroundTruth}}).ReasonCode=="ground_truth_provenance_invalid","14K.1 rejeita anotador nulo");
 }
 private static AuthorizedCorpusManifest.Asset Asset()=>new("asset-01","recording-01","group-01","composition-01","arrangement-01","vocal-reference",new string('a',64),"https://example.org/audio.wav","rights-holder","license-01",true,"consent-01",true,new[]{"synchronization-evaluation"},120,44100,null);
 private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);}
}
