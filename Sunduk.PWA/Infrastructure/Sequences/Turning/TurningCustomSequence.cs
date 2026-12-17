using System;
using NCPilot.PWA.Infrastructure.Sequences.Base;
using NCPilot.PWA.Infrastructure.Time;
using NCPilot.PWA.Infrastructure.Tools.Base;

namespace NCPilot.PWA.Infrastructure.Sequences.Turning
{
    public class TurningCustomSequence : CustomSequence
    {
        public CoordinateSystem CoordinateSystem { get; set; }
        public override string Operation => Templates.Operation.TurningCustomOperation(Machine, CoordinateSystem, Tool, CustomOperation, Coolant, TimeSpan.FromSeconds(MachineTime.FullTime));
        public override MachineType MachineType => MachineType.Turning;

        public TurningCustomSequence(Machine machine, CoordinateSystem coordinateSystem, Tool tool, string customOperation)
            : base(machine, tool, customOperation)
        {
            CoordinateSystem = coordinateSystem;
        }
    }
}
