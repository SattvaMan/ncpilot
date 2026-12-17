using NCPilot.PWA.Infrastructure.Tools.Base;

namespace NCPilot.PWA.Infrastructure.Tools.Turning
{
    public sealed class TurningSpecialTool : Tool
    {
        public override MachineType MachineType => MachineType.Turning;
        public override string CallDetails => $"{Name}";

        public TurningSpecialTool(int position, string name, ToolHand hand = ToolHand.Right)
        {
            Position = position;
            Name = name.Translate();
            Hand = hand;
        }
    }
}
