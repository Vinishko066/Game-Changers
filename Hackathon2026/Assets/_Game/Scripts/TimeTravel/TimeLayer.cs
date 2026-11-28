using System;

namespace GameChangers.TimeTravel
{
    public enum TimeLayer
    {
        Now,
        Future
    }

    [Flags]
    public enum TimeLayerMask
    {
        None = 0,
        Now = 1,
        Future = 2,
        Both = Now | Future
    }

    public static class TimeLayerMaskExtensions
    {
        public static bool Contains(this TimeLayerMask mask, TimeLayer layer)
        {
            return layer switch
            {
                TimeLayer.Now => (mask & TimeLayerMask.Now) != 0,
                TimeLayer.Future => (mask & TimeLayerMask.Future) != 0,
                _ => false
            };
        }
    }
}
