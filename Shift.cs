using System;
using System.Collections.Generic;
using System.Text;

namespace ShiftUI
{
    public record class Shift(
        int Id,
        DateTime ShiftStart,
        DateTime ShiftEnd,
        int ShiftDuration);

    public record class ShiftPost(
        DateTime ShiftStart,
        DateTime ShiftEnd,
        int ShiftDuration);
}
