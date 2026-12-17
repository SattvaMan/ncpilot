using NCPilot.PWA.Infrastructure.Tools.Turning.Base;

namespace NCPilot.PWA.Infrastructure.Tools.Turning
{
    public class TurningExternalBurnishingTool : TurningBurnishingTool
    {
        public override string CallDetails => $"{Name}";

        public TurningExternalBurnishingTool(int position, Types type, ToolHand hand = ToolHand.Right) : base(position, type, hand)
        {
        }
    }
}
