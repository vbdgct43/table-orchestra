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

var table = new TableArea();
table.SetCentre(1f, 0.7f, 1f);
table.SetEdge(1.4f, 1f);
Check(table.Ready && Math.Abs(table.Radius - 0.4f) < 1e-4, "second pinch sets radius");
Check(table.Contains(1.1f, 1.1f) && !table.Contains(2f, 1f), "seeds only land on the table");
table.SetEdge(9f, 9f);
Check(table.Radius == TableArea.MaxRadius, "radius is clamped");
