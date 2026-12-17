using NCPilot.PWA.Infrastructure.Sequences.Base;
using NCPilot.PWA.Infrastructure.Time;
using NCPilot.PWA.Infrastructure.Tools.Base;

namespace NCPilot.PWA.Infrastructure.Sequences.Base
{
    public abstract class CustomSequence : Sequence
    {
        public Machine Machine { get; set; }
        public Tool Tool { get; set; }
        public override string Name => $"Пользовательский переход";
        public override OperationTime MachineTime => new(0, 0);
        public string CustomOperation { get; set; }
        public CustomSequence(Machine machine, Tool tool, string customOperation)
        {
            Machine = machine;
            Tool = tool;
            CustomOperation = customOperation;
        }
    }
}
