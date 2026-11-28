using UnityEngine;

public abstract class RescueRobot : MonoBehaviour
{
    private const float InteractRange = 1.8f;

    // for test menu. test purposes only
    [SerializeField] private Survivor testTarget;

    // ENCAPSULATION
    [field: SerializeField] public float Energy {get; private set; }
    public float MaxEnergy { get; private set; }
    public Survivor Target { get; private set; }
    
    // 
    public bool IsOutOfEnergy => Energy < 1f;

    private bool isMoving;

    // ABSTRACTION
    public abstract string RobotType { get; }
    protected abstract float StartingEnergy { get; }
    protected abstract float MoveSpeed { get; }
    protected abstract float EnergyPerMeter { get; }
    protected abstract float RescueEnergyCost { get; }
    protected abstract bool CanEnter(Vector3 postion);
    protected abstract void PerformRescue(Survivor survivor);

    
    protected virtual void Awake()
    {
        MaxEnergy = StartingEnergy;
        Energy = MaxEnergy;
    }

    private void OnValidate()
    {
        Energy = Mathf.Clamp(Energy, 0f, StartingEnergy);
    }

    public void MoveToTarget(Survivor survivor)
    {
        if (survivor == null)
        {
            Debug.Log(RobotType + ": no survivor given");
            return;
        }

        if (survivor.IsRescued || survivor.IsLost)
        {
            Debug.Log(RobotType + ": that survivor cannot be helped");
            return;
        }

        if (IsOutOfEnergy)
        {
            Debug.Log(RobotType + ": out of energy");
        }

        Target = survivor;
        isMoving = true;
        Debug.Log(RobotType + ": mobing to " + survivor.name);
    }


    public void Rescue()
    {
        if (Target == null)
        {
            Debug.Log(RobotType + ": no target, move first");
            return;
        }

        if (Target.IsRescued || Target.IsLost)
        {
            Debug.Log(RobotType + ": nothing more to do here, done");
            return;
        }

        Vector3 offset = Target.transform.position - transform.position;
        offset.y = 0f;

        if (offset.magnitude > InteractRange)
        {
            Debug.Log(RobotType + ": too far to rescue");
            return;
        }

        if (!TrySpendEnergy(RescueEnergyCost))
        {
            Debug.Log(RobotType + ": not enough energy");
            return;
        }

        PerformRescue(Target);
    }

    // ENCAPSULATION: validated method TO gain energy
    public void Recharge(float amount)
    {
        if (amount <= 0f) return;

        Energy = Mathf.Clamp(Energy + amount, 0f, MaxEnergy);
    }
    
    // ENCAPSULATION: the validated method to spend energy
    private bool TrySpendEnergy(float amount)
    {
        if (amount < 0f) return false; // refuse negative energy
        if (amount > Energy) return false; // cannot afford it
       
        Energy = Mathf.Clamp(Energy - amount, 0f, MaxEnergy);
        return true;
    }

    private void Update()
    {
        if (!isMoving || Target == null) { return; }

        Vector3 toTarget = Target.transform.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= InteractRange)
        {
            isMoving = false;
            Debug.Log(RobotType + ": arrived. Energy left: " + Energy);
            return;
        }

        float step = Mathf.Min(MoveSpeed * Time.deltaTime, toTarget.magnitude);
        Vector3 next = transform.position + toTarget.normalized * step;
        next.y = transform.position.y; // maintain height

        if (!CanEnter(next))
        {
            isMoving = false;
            Debug.Log(RobotType + ": blocked at X: " + transform.position.x);
            return;
        }

        if (!TrySpendEnergy(step * EnergyPerMeter))
        {
            isMoving = false;
            Debug.Log(RobotType + ": out of energy");
            return;
        }

        transform.position = next;
    }


    [ContextMenu("Test: Move to target")]
    protected void TestMove() { MoveToTarget(testTarget); }

    [ContextMenu("Test: Rescue")]
    protected void TextRescue() { Rescue(); }

    [ContextMenu("Test: spend 30")]
    protected void TestSpend30() { Debug.Log("TrySpend30 returned" + TrySpendEnergy(30f) + " | Energy now: " + Energy); }

    [ContextMenu("Test: Spend 1000")]
    protected void TestSpend1000() { Debug.Log("TrySpend1000 returned" + TrySpendEnergy(1000f) + " | energy now: " + Energy); }

    [ContextMenu("Test: Spend -10")]
    protected void TestSpendMinus10() { Debug.Log("TrySpendMinus10 returned" + TrySpendEnergy(-10f) + " | energy now: " + Energy); }

    [ContextMenu("Test: Recharge +50")]
    protected void TestRecharge() { Recharge(50f); Debug.Log("Recharge returned | energy now: " + Energy);}
}
