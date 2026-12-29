using Lyravoxen.Services;
using Lyravoxen;

var passed = 0;
void Check(string name, string input, bool expected)
{
    var actual = GeminiResponseJsonParser.TryParseObjectWithArrayProperty(input, "lines") is not null;
    if (actual != expected) throw new InvalidOperationException($"FAIL: {name}");
    Console.WriteLine($"OK: {name}");
    passed++;
}

Check("bare JSON object", "{\"lines\":[{\"index\":0}]}", true);
Check("fenced JSON with surrounding prose", "Here is the result:\n```json\n{\"lines\":[]}\n```", true);
Check("first complete object survives trailing comma and wrapper data", "{\"lines\":[{\"index\":0}]},\n\"extra\"", true);
Check("braces inside JSON strings do not end the object", "{\"note\":\"{literal}\",\"lines\":[]}", true);
Check("object without lines is rejected", "{\"other\":[]}", false);
Check("malformed object is rejected", "{\"lines\":[,]}", false);
Check("empty input is rejected", "", false);
Console.WriteLine($"PASS: {passed} parser cases");

var reference = new[] {
    "silver morning carries bright colors",
    "quiet rivers cross the open valley",
    "distant lanterns mark the winding road",
    "gentle breezes move across the garden"
};
var partial = Field438.MatchCards(reference,
    new[] { "intro background title frame", reference[1], reference[2] }, null, null, .85, out var covered);
if (partial.Length != 2 || covered != 2 || partial[0].FirstLine != 1)
    throw new InvalidOperationException("FAIL: initial visual omission should yield ordered partial coverage");
Console.WriteLine("OK: initial visual omission yields a reviewable partial mapping");

var gap = Field438.MatchCards(reference,
    new[] { reference[0], reference[2], reference[3] }, null, null, .85, out covered);
if (gap.Length != 3 || covered != 3 || gap[1].FirstLine != 2)
    throw new InvalidOperationException("FAIL: missing visual card should preserve later ordered mappings");
Console.WriteLine("OK: a missing visual card does not discard later ordered mappings");

var repeated = new[] { reference[0], reference[1], reference[0], reference[3] };
var ambiguous = Field438.MatchCards(repeated,
    new[] { reference[0] }, null, null, .85, out covered);
if (ambiguous.Length != 0 || covered != 0)
    throw new InvalidOperationException("FAIL: repeated visual phrase should remain ambiguous");
Console.WriteLine("OK: repeated visual phrase remains unmatched when occurrence is ambiguous");
