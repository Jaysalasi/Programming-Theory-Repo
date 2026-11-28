using UnityEngine;


// POLYMORPH HERE
// GETS FROM RESCUEROBOT
public class MedicRobot : RescueRobot
{
    public override string RobotType => "Medic Robot";

    protected override float StartingEnergy => 90f;
    protected override float MoveSpeed => 2.5f;
    protected override float EnergyPerMeter => 1.0f;
    protected override float RescueEnergyCost => 12f;


    protected override bool CanEnter(Vector3 position)
    {
        return !Arena.IsOverGap(position);
    }

    protected override void PerformRescue(Survivor survivor)
    {
        survivor.Heal(30f);
        survivor.AddRescueProgress(10f);
        Debug.Log(RobotType + ": treated " + survivor.name + ", health: " + survivor.Health + ", progress: " + survivor.RescueProgress + ", energy: " + Energy);
    }
}
