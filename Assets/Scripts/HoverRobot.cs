using UnityEngine;


// POLYMORPH HERE
// GETS FROM RESCUEROBOT
public class HoverRobot : RescueRobot
{
  public override string RobotType => "Hover Robot";

  protected override float StartingEnergy => 100f;
  protected override float MoveSpeed => 3.5f;
  protected override float EnergyPerMeter => 1.6f;
  protected override float RescueEnergyCost => 10f;


//   POLYMORPHISM : settting function functionality based on where it is used
  protected override bool CanEnter(Vector3 position)
    {
        return true;
    }

    protected override void PerformRescue(Survivor survivor)
    {
        survivor.AddRescueProgress(25f);
        Debug.Log(RobotType + ": winched up " + survivor.name + ": progress = " + survivor.RescueProgress + ", energy: " + Energy);
        
    }
}
