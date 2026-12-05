using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GatherInput gatherInput;
    public StateMachine stateMachine;
    public PhysicsControl physicsControl;
    public Animator anim;
    public PlayerStats playerStats;

    private BaseAbility[] playerAbilities;

    public bool FacingRight = true;

    [Header("Current Weapon")]
    public GameObject currentWeaponPrefab;
    public ItemTypes currentWeaponType;

    [Header("Primary Weapon")]
    public GameObject primaryWeaponPrefab;

    [Header("Secondary Weapon")]
    public GameObject secondaryWeaponPrefab;

    [Header("WeaponPositions")]
    [SerializeField] private Transform standingWeaponPosition;
    [SerializeField] private Transform crouchWeaponPosition;
    [SerializeField] private Transform shootUpWeaponPosition;

    [Header("GunPositions")]
    [SerializeField] private Transform standingGunPosition;
    [SerializeField] private Transform crouchGunPosition;
    [SerializeField] private Transform shootUpGunPosition;
    
    private Transform currentWeaponPosition;

    private void Awake()
    {
        stateMachine = new StateMachine();
        playerAbilities = GetComponents<BaseAbility>();
        stateMachine.arrayOfAbilities = playerAbilities;
    }

    private void Update()
    {
        foreach(BaseAbility ability in playerAbilities)
        {
            if(ability.thisAbilityState == stateMachine.currentState)
            {
                ability.ProcessAbility();
            }
            ability.UpdateAnimator();
        }
        Debug.Log("Current state : " + stateMachine.currentState);
    }

    private void FixedUpdate()
    {
        foreach (BaseAbility ability in playerAbilities)
        {
            if (ability.thisAbilityState == stateMachine.currentState)
            {
                ability.ProcessFixedAbility();
            }
        }
    }
    public void Flip()
    {
        if (FacingRight == true && gatherInput.horizontalInput < 0)
        {
            transform.Rotate(0, 180, 0);
            FacingRight = false;
        }
        else if (FacingRight == false && gatherInput.horizontalInput > 0)
        {
            transform.Rotate(0, 180, 0);
            FacingRight = true;
        }
    }
    public void ForceFlip()
    {
        transform.Rotate(0, 180, 0);
        FacingRight = !FacingRight;
    }

    public void SetCrouchShootPosition()
    {
        if(currentWeaponType == ItemTypes.PrimaryWeapon)
        {
            currentWeaponPrefab.transform.position = crouchWeaponPosition.position;
            currentWeaponPosition = crouchWeaponPosition;
        }else if(currentWeaponType == ItemTypes.SecondaryWeapon)
        {
            currentWeaponPrefab.transform.position = crouchGunPosition.position;
            currentWeaponPosition = crouchGunPosition;
        }
            SetWeaponRotation(0,0,0);
    }

    public void SetStandShootPosition()
    {
        if(currentWeaponType == ItemTypes.PrimaryWeapon)
        {
            currentWeaponPrefab.transform.position = standingWeaponPosition.position;
            currentWeaponPosition = standingWeaponPosition;
        }else if(currentWeaponType == ItemTypes.SecondaryWeapon)
        {
            currentWeaponPrefab.transform.position = standingGunPosition.position;
            currentWeaponPosition = standingGunPosition;
        }
        SetWeaponRotation(0,0,0);
    }

    public void SetShootUpShootPosition()
    {
        if(currentWeaponType == ItemTypes.PrimaryWeapon)
        {
            currentWeaponPrefab.transform.position = shootUpWeaponPosition.position;
            currentWeaponPosition = shootUpWeaponPosition;
        }else if(currentWeaponType == ItemTypes.SecondaryWeapon)
        {
            currentWeaponPrefab.transform.position = shootUpGunPosition.position;
            currentWeaponPosition = shootUpGunPosition;
        }
        SetWeaponRotation(0,0,90);
    }

    private void SetWeaponRotation(float x, float y, float z)
    {
            currentWeaponPrefab.transform.localEulerAngles = new Vector3(x, y, z);
    }

    public void ActivateCurrentWeapon()
    {
        currentWeaponPrefab.SetActive(true);
    }
    public void DeactivateCurrentWeapon()
    {
        currentWeaponPrefab.SetActive(false);
    }
    
}
