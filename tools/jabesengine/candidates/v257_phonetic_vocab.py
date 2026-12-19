"""Candidate dialect mappings for eSpeak IPA -> the fixed APT vocabulary.
These approximations are hypotheses, not verified sung pronunciation."""
import unicodedata
from v112_ptbr import Pronunciation
class CompatiblePronunciation(Pronunciation):
    def convert(self,ipa):
        s=unicodedata.normalize("NFC",ipa)
        # Preserve nasal vowels after approximate dialect mapping, instead of
        # dropping the combining tilde or accepting unknown phone IDs.
        for x,y in (("ɐ̃","ã"),("ʊ̃","ũ"),("ɪ̃","ĩ"),("æ","a"),("ə","e"),("ŋ","n"),("y","i")):
            s=s.replace(x,y)
        s=unicodedata.normalize("NFC",s)
        return super().convert(s)
