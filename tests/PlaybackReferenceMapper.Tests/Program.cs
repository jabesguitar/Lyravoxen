using Lyravoxen.Services;

ChromaSubsequenceAlignerTests.Run();

static void Check(bool condition, string name)
{
    if (!condition) throw new Exception("Falha: " + name);
    Console.WriteLine("OK: " + name);
}