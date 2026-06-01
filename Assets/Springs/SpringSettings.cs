using System;

namespace Springs
{
    [Serializable]
    public struct SpringSettings
    {
        public float angularFrequency;
        public float dampingRatio;
        // public float maximumVelocity;
        public float fallAsleepDuration;

        public static SpringSettings Default => new()
        {
            angularFrequency = 5f,
            dampingRatio = 1f,
            // maximumVelocity = -1f,
            fallAsleepDuration = 1f
        };
    }
}
