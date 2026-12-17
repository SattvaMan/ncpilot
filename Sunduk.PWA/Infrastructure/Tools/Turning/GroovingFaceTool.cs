using NCPilot.PWA.Infrastructure.Tools.Base;
using NCPilot.PWA.Infrastructure.Tools.Turning.Base;

namespace NCPilot.PWA.Infrastructure.Tools.Turning
{
    public class GroovingFaceTool : TurningGroovingTool
    {
        public override string Name => $"KANAVA TORC";

        public override MachineType MachineType => MachineType.Turning;
        public override string CallDetails => $"{Name} {Width}MM {(ZeroPoint == Point.Bottom ? "KAK PROHOD" : "KAK RAST")}";

        public GroovingFaceTool(
            int position,
            double width,
            Point zeroPoint,
            ToolHand hand = ToolHand.Right,
            double cornerRadius = 0.2)
            : base(position, width, zeroPoint, hand, cornerRadius)
        {

        }
    }
}
    

