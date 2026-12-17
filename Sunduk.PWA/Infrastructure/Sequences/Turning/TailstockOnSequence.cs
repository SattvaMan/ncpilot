using Microsoft.Extensions.Options;
using NCPilot.PWA.Infrastructure.Sequences.Base;
using NCPilot.PWA.Infrastructure.Time;
using NCPilot.PWA.Infrastructure.Tools.Base;

namespace NCPilot.PWA.Infrastructure.Sequences.Turning
{
    public class TailstockOnSequence : Sequence
    {
        public override string Operation => Templates.Operation.TailstockOn(Machine);
        public override string Name => "Подвод задней бабки";
        public override MachineType MachineType => MachineType.Turning;
        public override OperationTime MachineTime => new(0, 15);
        public Machine Machine { get; set; }

        public TailstockOnSequence(Machine machine)
        {
            Machine = machine;
        }
    }
}