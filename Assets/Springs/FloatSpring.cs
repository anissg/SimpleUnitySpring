using System;
using UnityEngine;

namespace Springs
{
    public class FloatSpring : SpringBase<float>
    {
        private float _velocity;
        private float _sleepTimer;

        public float Velocity => _velocity;
        public override bool IsSleeping => _sleepTimer >= settings.fallAsleepDuration;

        public FloatSpring() { }
        
        public FloatSpring(SpringSettings settings)
        {
            this.settings = settings;
        }

        public override void SetGoal(float goal, bool instant = false)
        {
            base.SetGoal(goal, instant);
            if (!instant)
            {
                _sleepTimer = 0f;
            }
        }

        protected override void StopSpring()
        {
            base.StopSpring();
            _velocity = 0f;
            _sleepTimer = settings.fallAsleepDuration;
        }

        public override void Update(float deltaTime)
        {
            if (IsSleeping) return;

            // if (settings.maximumVelocity > 0f)
            // {
            //     _velocity = Mathf.Clamp(_velocity, -settings.maximumVelocity, settings.maximumVelocity);
            // }

            SpringSolver(deltaTime);

            if (EvaluateValueChange())
            {
                _sleepTimer = 0f;
            }
            else
            {
                _sleepTimer += deltaTime;
            }
        }

        public override void Nudge(float strength)
        {
            _velocity += strength;
            _sleepTimer = 0f;
        }

        protected override void SpringSolver(float deltaTime)
        {
            if (settings.angularFrequency < 0.0001f) return;

            if (settings.dampingRatio < 0f) settings.dampingRatio = 0f;

            var n1 = _value - _goal;
            var n2 = _velocity;

            if (settings.dampingRatio > 1.0001f) // Over-damped
            {
                var za = -settings.angularFrequency * settings.dampingRatio;
                var zb = settings.angularFrequency * Mathf.Sqrt(settings.dampingRatio * settings.dampingRatio - 1f);
                var z1 = za - zb;
                var z2 = za + zb;
                var e1 = Mathf.Exp(z1 * deltaTime);
                var e2 = Mathf.Exp(z2 * deltaTime);
                var c1 = (n2 - n1 * z2) / (-2f * zb);
                var c2 = n1 - c1;
                _value = _goal + c1 * e1 + c2 * e2;
                _velocity = c1 * z1 * e1 + c2 * z2 * e2;
            }
            else if (settings.dampingRatio > 0.9999f) // Critically damped
            {
                var exp = Mathf.Exp(- settings.angularFrequency * deltaTime);
                var c1 = n2 + settings.angularFrequency * n1;
                var c2 = n1;
                var res = (c1 * deltaTime + c2) * exp;
                _value = _goal + res;
                _velocity = c1 * exp - res * settings.angularFrequency;
            }
            else // Under-damped
            {
                var omegaZeta = settings.angularFrequency * settings.dampingRatio;
                var alpha = settings.angularFrequency * Mathf.Sqrt(1f - settings.dampingRatio * settings.dampingRatio);
                var exp = Mathf.Exp((0f - omegaZeta) * deltaTime);
                var cos = Mathf.Cos(alpha * deltaTime);
                var sin = Mathf.Sin(alpha * deltaTime);
                var c1 = n1;
                var c2 = (n2 + omegaZeta * n1) / alpha;
                _value = _goal + exp * (c1 * cos + c2 * sin);
                _velocity = (0f - exp) * ((c1 * omegaZeta - c2 * alpha) * cos + (c1 * alpha + c2 * omegaZeta) * sin);
            }
        }

        protected override bool EvaluateValueChange(bool force = false)
        {
            bool hasChanged = force || Mathf.Abs(_value - _lastValue) > minimumDelta;
        
            if (hasChanged)
            {
                _lastValue = _value;
                NotifyValueChanged();
            }
            return hasChanged;
        }
    }
}
