using UnityEngine;


// POLYMORPH
// GETS FROM RESCUEROBOT
public class WheeledRobot : RescueRobot
{
   public override string RobotType => "Wheeled Robot";

   protected override float StartingEnergy => 80f;
   protected override float MoveSpeed => 6f;
   protected override float EnergyPerMeter => 0.8f;
   protected override float RescueEnergyCost => 8f;

   protected override bool CanEnter(Vector3 position)
    {
        return !Arena.IsOverGap(position);
    }

    protected override void PerformRescue(Survivor survivor)
    {
        survivor.AddRescueProgress(20f);
        Debug.Log(RobotType + " rescued " + survivor.name + ": progress " + survivor.RescueProgress + ", energy: " + Energy);
    }

}