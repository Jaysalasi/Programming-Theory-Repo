using UnityEngine;

public class RescueDrill : MonoBehaviour
{
    [SerializeField] private Survivor survivor;
    [SerializeField] private RescueRobot[] robots;

    [ContextMenu("Test: To me my X-Men")] 
    private void EveryoneMove()
    {
        foreach (RescueRobot robot in robots)
        {
            robot.MoveToTarget(survivor);
        }
    }

    [ContextMenu("Text: Everyone Rescue")]
    private void EveryoneRescue()
    {
        foreach (RescueRobot robot in robots)
        robot.Rescue();
    }

    [ContextMenu("Test: Who are you?")]
    private void WhoAreYou()
    {
        foreach (RescueRobot robot in robots)
        Debug.Log("variable type: RescueRobot | Real type: " + robot.GetType().Name + " | RobotType: " + robot.RobotType);
    }
}
