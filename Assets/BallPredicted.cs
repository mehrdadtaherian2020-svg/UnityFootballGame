// BallPredicted.cs
using PurrNet.Prediction;
using UnityEngine;

[DisallowMultipleComponent]
public class BallPredicted : PredictedIdentity<BallPredicted.State>
{
    [Header("Optional")]
    [SerializeField] private PredictedRigidbody2D _rigidbody;

    // وضعیت توپ؛ اگر چیزی لازم داری اضافه کن (مثلاً آخرین سرعت معتبر، فلگ‌ها و ...)
    public struct State : IPredictedData<State>
    {
        public void Dispose() { }
    }

    // برای ورژن بدون INPUT نیازی به GetFinalInput نیست — این متد را حذف کن

    // شبیه‌سازی توپ؛ اگر منطق خاصی نداری می‌تواند خالی باشد (فیزیک را PredictedRigidbody2D اداره می‌کند)
    protected override void Simulate(ref State state, float delta)
    {
        // مثال: اگر بخواهی سقف سرعت بگذاری
        // if (_rigidbody != null)
        // {
        //     var v = _rigidbody.velocity;
        //     v = Vector2.ClampMagnitude(v, 20f);
        //     _rigidbody.velocity = v;
        // }
    }

    // اگر لازم داری وضعیت یونیتی را به/از State آینه کنی، این دو را پیاده کن
    // protected override void GetUnityState(ref State state) { /* read from components into state */ }
    // protected override void SetUnityState(State state) { /* apply state to components */ }
}
