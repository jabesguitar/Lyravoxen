import csv, json, tempfile, wave, sys
from pathlib import Path

# Local import (run from repo root): python tests/validate_authorized_corpus_manifest_tests.py
sys.path.insert(0, str(Path('tools/whisperx-aligner').resolve()))
import validate_authorized_corpus_manifest as v
import preflight_authorized_corpus as p
import make_authorized_corpus_manifest as m

def write_wav(path: Path, frames=1600, fr=16000):
    path.parent.mkdir(parents=True, exist_ok=True)
    with wave.open(str(path), 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(fr)
        w.writeframes((b'\x00\x01' * frames))

def write_csv(path: Path, offset=0.0):
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open('w', encoding='utf-8', newline='') as f:
        w = csv.DictWriter(f, fieldnames=['word','start','end','section_id','occurrence_id','layer'])
        w.writeheader(); w.writerow({'word':'ola','start':offset,'end':offset+0.2,'section_id':'s1','occurrence_id':'1','layer':'lead'})
        w.writerow({'word':'mundo','start':offset+0.3,'end':offset+0.6,'section_id':'s1','occurrence_id':'1','layer':'lead'})

def base_root():
    root = Path(tempfile.mkdtemp(prefix='lyra-manifest-'))
    for i, split in enumerate(['train','calibration','holdout'], start=1):
        write_wav(root/f'audio/louvor-00{i}-vocal.wav', frames=16000+i)
        write_wav(root/f'audio/louvor-00{i}-inst.wav', frames=17000+i)
        (root/'lyrics').mkdir(exist_ok=True); (root/'evidence').mkdir(exist_ok=True)
        (root/f'lyrics/louvor-00{i}.txt').write_text(f'letra {i}\n', encoding='utf-8')
        (root/f'evidence/louvor-00{i}-rights.txt').write_text('ok\n', encoding='utf-8')
        (root/f'evidence/louvor-00{i}-consent.txt').write_text('ok\n', encoding='utf-8')
        for index, who in enumerate([('a',False),('b',False),('adj',True)]):
            write_csv(root/f'annotations/louvor-00{i}.{who[0]}.csv', offset=i*0.01+index*0.001)
    return root

def cases_for(root):
    cases = []
    for i, split in enumerate(['train','calibration','holdout'], start=1):
        cases.append({
            'recording_id': f'rec-00{i}', 'song_identity': f'song-00{i}', 'arrangement_identity':'arr', 'split': split,
            'vocal_audio_path': f'audio/louvor-00{i}-vocal.wav', 'instrumental_audio_path': f'audio/louvor-00{i}-inst.wav',
            'lyrics_path': f'lyrics/louvor-00{i}.txt', 'rights_reference': f'R{i}', 'consent_reference': f'C{i}',
            'rights_evidence_path': f'evidence/louvor-00{i}-rights.txt', 'consent_evidence_path': f'evidence/louvor-00{i}-consent.txt',
            'annotations': [
                {'annotator_id':'ann-a','annotation_revision':'r1','is_adjudicated':False,'path':f'annotations/louvor-00{i}.a.csv'},
                {'annotator_id':'ann-b','annotation_revision':'r1','is_adjudicated':False,'path':f'annotations/louvor-00{i}.b.csv'},
                {'annotator_id':'adj','annotation_revision':'r1','is_adjudicated':True,'path':f'annotations/louvor-00{i}.adj.csv'},
            ]
        })
    return cases

def expect_error(fn, needle):
    try:
        fn()
    except Exception as ex:
        msg = str(ex)
        assert needle in msg, (needle, msg)
        return
    raise AssertionError(f'expected error containing {needle}')

def test_build_and_validate_ok():
    root = base_root(); cases = cases_for(root)
    rep = p.preflight(_write_cases(root,cases), root)
    assert rep['status'] == 'preflight_ok', rep
    manifest = m.build_manifest(root, cases, owner='local-owner', schema_version=2)
    vr = v.validate_manifest(manifest, root)
    assert vr['status'] == 'authorized_manifest_validated'
    assert vr['recordingCount'] == 3


def test_annotator_case_alias_rejected():
    root = base_root(); cases = cases_for(root)
    cases[0]['annotations'][1]['annotator_id'] = 'Ann-A'
    manifest = m.build_manifest(root, cases, owner='local-owner', schema_version=2)
    expect_error(lambda: v.validate_manifest(manifest, root), 'annotation_identity_or_hash_invalid')
    assert p.preflight(_write_cases(root,cases),root)['status'] == 'preflight_failed'

def _write_cases(root,cases):
    pth = root/'cases.json'; pth.write_text(json.dumps(cases,ensure_ascii=False,indent=2),encoding='utf-8'); return pth

def test_reject_split_leakage():
    root = base_root(); cases = cases_for(root)
    cases[1]['song_identity'] = cases[0]['song_identity']  # same song across splits
    expect_error(lambda: v.validate_manifest(m.build_manifest(root,cases,owner='o'), root), 'song_identity_leaks_across_splits')

def test_reject_dev_split_for_csharp_manifest():
    root = base_root(); cases = cases_for(root)
    cases[0]['split'] = 'dev'
    expect_error(lambda: m.build_manifest(root,cases,owner='o'), 'split must be train, calibration or holdout')

def test_reject_unknown_field():
    root = base_root(); cases = cases_for(root)
    manifest = m.build_manifest(root,cases,owner='o')
    manifest['unexpected'] = True
    expect_error(lambda: v.validate_manifest(manifest, root), 'manifest_unknown_fields')

def test_reject_missing_rights_evidence_schema2():
    root = base_root(); cases = cases_for(root)
    manifest = m.build_manifest(root,cases,owner='o',schema_version=2)
    del manifest['recordings'][0]['rightsEvidenceSha256']
    expect_error(lambda: v.validate_manifest(manifest, root), 'rights_consent_evidence_binding_missing')

def test_reject_path_escape():
    root = base_root(); cases = cases_for(root)
    cases[0]['lyrics_path'] = '../escape.txt'
    expect_error(lambda: m.build_manifest(root,cases,owner='o'), 'path traversal/invalid')

def test_reject_duplicate_audio_hash():
    root = base_root(); cases = cases_for(root)
    # make instrumental of case 2 identical bytes to case 1 vocal
    src = root/'audio/louvor-001-vocal.wav'
    dst = root/'audio/louvor-002-inst.wav'
    dst.write_bytes(src.read_bytes())
    expect_error(lambda: v.validate_manifest(m.build_manifest(root,cases,owner='o'),root), 'duplicate_content_hash')

def test_reject_nonboolean_annotation_role():
    root = base_root(); cases = cases_for(root)
    cases[0]['annotations'][0]['is_adjudicated'] = 'false'
    expect_error(lambda: m.build_manifest(root,cases,owner='o'), 'must be boolean')

def test_reject_nonfinite_csv():
    root = base_root(); cases = cases_for(root)
    path = root / cases[0]['annotations'][0]['path']
    path.write_text('word,start,end,section_id,occurrence_id,layer\nola,0,inf,s1,1,lead\nmundo,1,2,s1,1,lead\n',encoding='utf-8')
    assert p.preflight(_write_cases(root,cases),root)['status'] == 'preflight_failed'

def test_preflight_rejects_truncated_pcm():
    root = base_root(); cases = cases_for(root)
    path = root / cases[0]['vocal_audio_path']
    path.write_bytes(path.read_bytes()[:-1])
    report = p.preflight(_write_cases(root,cases),root)
    assert report['status'] == 'preflight_failed', report
    assert any('truncated PCM' in e for e in report['errors']), report

def test_preflight_rejects_out_of_duration_annotation():
    root = base_root(); cases = cases_for(root)
    write_csv(root / cases[0]['annotations'][0]['path'], offset=1.0)
    report = p.preflight(_write_cases(root,cases),root)
    assert report['status'] == 'preflight_failed', report
    assert any('annotation_outside_vocal_duration' in e for e in report['errors']), report

def test_preflight_rejects_missing_identity_and_cross_section_occurrence():
    root = base_root(); cases = cases_for(root)
    path = root / cases[0]['annotations'][0]['path']
    for row, reason in [
        ('mundo,0.3,0.6,s1,1,', 'empty_lexical_or_identity_field'),
        ('mundo,0.3,0.6,s2,1,lead', 'occurrence_multiple_sections'),
    ]:
        path.write_text('word,start,end,section_id,occurrence_id,layer\nola,0,0.2,s1,1,lead\n'+row+'\n',encoding='utf-8')
        report = p.preflight(_write_cases(root,cases),root)
        assert report['status'] == 'preflight_failed', report
        assert any(reason in e for e in report['errors']), report

def main():
    tests = [test_preflight_rejects_truncated_pcm, test_preflight_rejects_out_of_duration_annotation, test_preflight_rejects_missing_identity_and_cross_section_occurrence, test_reject_nonboolean_annotation_role, test_reject_nonfinite_csv, test_build_and_validate_ok, test_annotator_case_alias_rejected, test_reject_split_leakage, test_reject_dev_split_for_csharp_manifest, test_reject_unknown_field, test_reject_missing_rights_evidence_schema2, test_reject_path_escape, test_reject_duplicate_audio_hash]
    failed = 0
    for t in tests:
        try:
            t(); print('OK', t.__name__)
        except Exception as ex:
            failed += 1; print('FAIL', t.__name__, ex)
    print(f'{len(tests)-failed}/{len(tests)} passed')
    return 1 if failed else 0

if __name__ == '__main__':
    raise SystemExit(main())
