public interface ITimeObserver
{
    void OnTimeChanged(float normalizedTime, TimeOfDay phase);
}