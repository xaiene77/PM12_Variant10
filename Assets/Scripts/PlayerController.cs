using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public sealed class PlayerController : MonoBehaviour
{
    public GameManager Owner;
    public Rigidbody2D Body {get; private set;}
    public Vector2 Direction {get; private set;}
    bool waitRelease;
    Vector2 held, pending;
    void Awake()
    {
        Body = GetComponent<Rigidbody2D>();
        Body.gravityScale = 0;
        Body.freezeRotation = true;
        Body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        gameObject.AddComponent<CircleCollider2D>().radius = Board.Radius / 100f;
    }
    public void Stop()
    {
        held = pending = Vector2.zero;
        Direction = Vector2.zero;
        Body.linearVelocity = Vector2.zero;
        Body.angularVelocity = 0;
    }
    public void ResetPlayer()
    {
        Stop();
        Body.position = GameManager.World(Board.StartX, Board.StartY);
        waitRelease = true;
    }
    static bool Key(KeyCode a,KeyCode b)
    {
        return Input.GetKey(a) || Input.GetKey(b) || Input.GetKeyDown(a) || Input.GetKeyDown(b);
    }
    // Сохраняем короткое нажатие, даже если отпускание пришлось до FixedUpdate.
    public void SampleInput()
    {
        if (!Owner.Program.Playing) return;
        Vector2 v = Owner.Pad;
        if(Key(KeyCode.A,KeyCode.LeftArrow)) v.x--;
        if(Key(KeyCode.D,KeyCode.RightArrow)) v.x++;
        if(Key(KeyCode.W,KeyCode.UpArrow)) v.y++;
        if(Key(KeyCode.S,KeyCode.DownArrow)) v.y--;
        if (waitRelease)
        {
            if(v == Vector2.zero) waitRelease = false;
            return;
        }
        held = v;
        if (v != Vector2.zero) pending = v;
    }
    void FixedUpdate()
    {
        if (!Owner.Program.Playing || waitRelease) { Stop(); return; }
        Vector2 v = held == Vector2.zero ? pending : held;
        pending = Vector2.zero;
#if UNITY_EDITOR
        if(Owner.Testing) v = Owner.TestDirection;
#endif
        Direction = Vector2.ClampMagnitude(v,1);
        Body.linearVelocity = Direction * (Board.Speed / 100f);
    }
}
