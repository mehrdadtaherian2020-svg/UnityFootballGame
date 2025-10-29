using PurrNet.Prediction;
using UnityEngine;

public class PlayerMovement2D
    : PredictedIdentity<PlayerMovement2D.Input, PlayerMovement2D.State>
{
    [SerializeField] private PredictedRigidbody2D _rigidbody;
    [SerializeField] private float _moveSpeed = 5f;

    // شبیه‌سازی در هر تیک (روی سرور و کلاینت)
    protected override void Simulate(Input input, ref State state, float delta)
    {
        // فقط محور X استفاده می‌شود
        Vector2 velocity = _rigidbody.velocity;
        velocity.x = input.direction.x * _moveSpeed;  // سرعت ثابت در جهت ورودی
        _rigidbody.velocity = velocity;
    }

    // گرفتن ورودی واقعی از بازیکن محلی
    protected override void GetFinalInput(ref Input input)
    {
        float h = UnityEngine.Input.GetAxisRaw("Horizontal");  // -1 تا 1
        input.direction = new Vector2(h, 0);
    }

    // وضعیت (فعلاً خالی)
    public struct State : IPredictedData<State>
    {
        public void Dispose() { }
    }

    // ورودی (فقط جهت حرکت)
    public struct Input : IPredictedData
    {
        public Vector2 direction;
        public void Dispose() { }
    }
}
