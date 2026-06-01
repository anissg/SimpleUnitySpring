using System;

namespace Springs
{
    [Serializable]
    public abstract class SpringBase<T>
    {
        public SpringSettings settings = SpringSettings.Default;
    
        public float minimumDelta = 0.01f;

        protected T _goal;
        protected T _value;
        protected T _lastValue;

        public T Goal => _goal;
        public T Value => _value;
        public abstract bool IsSleeping { get; }

        public event Action<T> OnValueChanged;

        public virtual void SetGoal(T goal, bool instant = false)
        {
            _goal = goal;

            if (instant)
            {
                StopSpring();
            }
        }

        protected virtual void StopSpring()
        {
            _value = _goal;
            EvaluateValueChange(force: true);
        }

        public abstract void Update(float deltaTime);
        public abstract void Nudge(T strength);
    
        protected abstract void SpringSolver(float deltaTime);

        protected abstract bool EvaluateValueChange(bool force = false);

        protected void NotifyValueChanged()
        {
            OnValueChanged?.Invoke(_value);
        }
    }
}
