using System;
using TableOrchestra.Core;

static void Check(bool ok, string name)
{
    if (!ok) throw new Exception("FAIL " + name);
    Console.WriteLine("ok " + name);
}

Check(Sequencer.Step(0f, 0f, 1f, 8) == 0, "centre is first step");
Check(Sequencer.Step(5f, 0f, 1f, 8) == 7, "outside clamps to last step");
Check(Math.Abs(Sequencer.Pitch(-1f, -0.0001f) - 1f) < 1e-4, "start angle is root note");
Check(Sequencer.Pitch(1f, 0f) > 1f, "other angles are higher");
