using UnityEngine;

public class Survivor : MonoBehaviour
{

    // ENCAPSULATION
    public const float MaxHealth = 100f;
    public const float MaxProgress = 100f;

    [field: SerializeField] public string SurvivorName { get; private set; } = "Survivor";
    [field: SerializeField] public float Health { get; private set; } = 60f;
    [field: SerializeField] public float RescueProgress { get; private set; } = 0f;

    [SerializeField] private float healthDrainPerSecond  = 2f;

    private Renderer cachedRenderer;
    private bool reportedEnd;
     
    public bool IsRescued => RescueProgress >= MaxProgress;
    public bool IsLost => Health <= 0f && !IsRescued;
    public Vector3 Position => transform.position;


    private void Awake()
    {
        cachedRenderer = GetComponent<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsRescued && !IsLost)
        Health = Mathf.Max(0f, Health - healthDrainPerSecond * Time.deltaTime);

        UpdateColor();
        ReportEndOnce();
        
    }

    public void Heal(float amount)
    {
        if (amount <= 0f || IsRescued || IsLost) return; // validate 
        Health = Mathf.Clamp(Health + amount, 0f, MaxHealth); // keep in range: private set used here
    }

    public void AddRescueProgress(float amount)
    {
        if (amount <= 0f || IsLost) return;
        RescueProgress = Mathf.Clamp(RescueProgress + amount, 0f, MaxProgress);
    }

    // 
    private void OnValidate()
    {
        // make sure HEALTH AND RESCUE PROGRESS DOES NOT GO PAST 100
        Health = Mathf.Clamp(Health, 1f, MaxHealth);
        RescueProgress = Mathf.Clamp(RescueProgress, 0f, MaxProgress);
        healthDrainPerSecond = Mathf.Max(0f, healthDrainPerSecond);
    }

    private void UpdateColor()
    {
         // visual feedback:::: green = rescued, grey = lost, red-to-orange = in danger
        if (cachedRenderer == null) 
        return;
        if (IsRescued) 
        cachedRenderer.material.color = new Color(0.2f, 0.9f, 0.3f);
        else if (IsLost)
        cachedRenderer.material.color = Color.gray;
        else
        cachedRenderer.material.color = Color.Lerp(Color.red, new Color(1f, 0.6f, 0.1f), Health / MaxHealth);
    
    }

    private void ReportEndOnce()
    {
        if (reportedEnd) return;
        if(IsRescued)
        {
            reportedEnd = true;
            Debug.Log(name + " was rescued");
        }
        else if (IsLost)
        {
            reportedEnd = true;
            Debug.Log(name + " was lost");
        }
    }



    // THESE CONTEXTMENU ARE FOR TESTING (ADDING VALUES TO HEALTH TYPE STUFF): AKA TEST HELPERS
    [ContextMenu("Test: Heal +30")]
    private void TestHeal()
    {
        Heal(30f);
        Debug.Log("After Heal(30) Health = " + Health);
    }

    

    [ContextMenu("Test: Progress")]
    private void TestProgress()
    {
        AddRescueProgress(50f);
        Debug.Log("After Heal(500) Health = " + Health);
    }


}
