using NCPilot.PWA.Infrastructure.Tools.Base;
using NCPilot.PWA.Infrastructure.Tools.Turning.Base;

namespace NCPilot.PWA.Infrastructure.Tools.Turning
{
    public class ThreadingExternalTool : ThreadingTool
    {
        public override MachineType MachineType => MachineType.Turning;
        public override string CallDetails => $"{Name} {Pitch} {Angle}";

        public ThreadingExternalTool(int position, double pitch, double angle, ToolHand hand = ToolHand.Right) 
            : base(position, pitch, angle, hand)
        {
        }
    }
}
