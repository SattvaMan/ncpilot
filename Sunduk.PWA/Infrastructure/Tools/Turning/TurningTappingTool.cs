using NCPilot.PWA.Infrastructure.Sequences;
using NCPilot.PWA.Infrastructure.Tools.Base;

namespace NCPilot.PWA.Infrastructure.Tools.Turning
{
    public sealed class TurningTappingTool : TappingTool
    {
        public override MachineType MachineType => MachineType.Turning;
        public override string CallDetails => $"{Name}";

        public TurningTappingTool(int position, Types type, double diameter, double pitch, ThreadStandard threadStandard, string standardTemplate = "", ToolHand hand = ToolHand.Right)
            :base(position, type, diameter, pitch, threadStandard, standardTemplate, hand)
        {
            Position = position;
            Type = type;
            Diameter = diameter;
            Pitch = pitch;
            ThreadStandard = threadStandard;
            StandardTemplate = standardTemplate;
            Hand = hand;
        }
    }
}
