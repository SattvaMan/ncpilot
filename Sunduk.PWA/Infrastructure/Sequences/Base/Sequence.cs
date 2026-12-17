using NCPilot.PWA.Infrastructure.Tools.Base;
using System;
using NCPilot.PWA.Infrastructure.Time;

namespace NCPilot.PWA.Infrastructure.Sequences.Base
{
    public abstract class Sequence
    {
        public abstract string Name { get; }
        public abstract string Operation { get; }
        public abstract OperationTime MachineTime { get; }
        public abstract MachineType MachineType { get; }
        public Coolant Coolant { get; set; } = Coolant.General;
    }
}
