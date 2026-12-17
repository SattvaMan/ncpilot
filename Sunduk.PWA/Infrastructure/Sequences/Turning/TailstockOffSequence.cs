using NCPilot.PWA.Infrastructure.Sequences.Base;
using NCPilot.PWA.Infrastructure.Time;
using NCPilot.PWA.Infrastructure.Tools.Base;

namespace NCPilot.PWA.Infrastructure.Sequences.Turning
{
    public class TailstockOffSequence : Sequence
    {
        public override string Operation => Templates.Operation.TailstockOff(Machine);
        public override string Name => "Отвод задней бабки";
        public override MachineType MachineType => MachineType.Turning;
        public override OperationTime MachineTime => new(0, 15);
        public Machine Machine { get; set; }

        public TailstockOffSequence(Machine machine)
        {
            Machine = machine;
        }
    }
}
