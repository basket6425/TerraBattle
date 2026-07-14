using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.XR;

/*
 * <summary>
 * This class handles all player animations
 * </summary>
 */
public class PlayerAnimator : NetworkBehaviour
{
    #region Animation names assignement
    private const string idleAnimName = "Idle_Shoot_Ar";
    private const string walkFrontAnimName = "WalkFront_Shoot_AR";
    private const string walkBackAnimName = "WalkBack_Shoot_AR";
    private const string walkRightAnimName = "WalkRight_Shoot_AR";
    private const string walkLeftAnimName = "WalkLeft_Shoot_AR";
    private const string sprintAnimName = "Run_gunMiddle_AR";
    //private const string jumpAnimName = "Jump";
    private const string shootAnimName = "Shoot_SingleShot_AR";
    //private const string reloadAnimName = "Reload";
    private const string DieAnimName = "Die";


    private static readonly int idleAnim = Animator.StringToHash("Idle_Shoot_Ar");
    private static readonly int walkFrontAnim = Animator.StringToHash("WalkFront_Shoot_AR");
    private static readonly int walkBackAnim = Animator.StringToHash("WalkBack_Shoot_AR");
    private static readonly int walkRightAnim = Animator.StringToHash("WalkRight_Shoot_AR");
    private static readonly int walkLeftAnim = Animator.StringToHash("WalkLeft_Shoot_AR");
    private static readonly int sprintAnim = Animator.StringToHash("Run_gunMiddle_AR");
    private static readonly int jumpAnim = Animator.StringToHash("Jump");
    private static readonly int shootAnim = Animator.StringToHash("Shoot_SingleShot_AR");
    private static readonly int reloadAnim = Animator.StringToHash("Reload");

    //private float jumpAnimTime = 0.5f;
    //private float shootAnimTime = 0.1f;
    //private float reloadAnimTime = 1.0f;
    #endregion

    #region KeyCodes assignement
    private List<KeyCode> walkFrontKeyCodes = new List<KeyCode> { KeyCode.UpArrow, KeyCode.W };
    private List<KeyCode> walkBackKeyCodes = new List<KeyCode> { KeyCode.DownArrow, KeyCode.S };
    private List<KeyCode> walkRightKeyCodes = new List<KeyCode> { KeyCode.RightArrow, KeyCode.D };
    private List<KeyCode> walkLeftKeyCodes = new List<KeyCode> { KeyCode.LeftArrow, KeyCode.A };
    private KeyCode sprintKey = KeyCode.LeftShift;
    private KeyCode jumpKey = KeyCode.Space;
    private KeyCode shootKey = KeyCode.Mouse0;
    private KeyCode reloadKey = KeyCode.R;
    #endregion

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        animator.CrossFade(idleAnimName, 0f);
    }

    /*
     * <summary>
     * Checks animation conditions by order of importance
     * </summary> 
     */
    void Update()
    {
        if (!IsOwner) return;

        if (PlayerManager.GetPlayerDead(OwnerClientId) == true) animator.CrossFade(DieAnimName, 0f);
        else
        {
            if (Input.GetKey(sprintKey)) animator.CrossFade(sprintAnimName, 0f);
            else
            {
                if (IsAnyKeyInListPressed(walkFrontKeyCodes)) animator.CrossFade(walkFrontAnimName, 0f);
                else if (IsAnyKeyInListPressed(walkBackKeyCodes)) animator.CrossFade(walkBackAnimName, 0f);
                else if (IsAnyKeyInListPressed(walkRightKeyCodes)) animator.CrossFade(walkRightAnimName, 0f);
                else if (IsAnyKeyInListPressed(walkLeftKeyCodes)) animator.CrossFade(walkLeftAnimName, 0f);
                else if (Input.GetKeyDown(shootKey)) animator.CrossFade(shootAnimName, 0f);
                else animator.CrossFade(idleAnimName, 0f);
            }
        }
    }

    private bool IsAnyKeyInListPressed(List<KeyCode> keyCodes)
    {
        foreach (KeyCode keyCode in keyCodes)
        {
            if (Input.GetKey(keyCode))
            {
                return true;
            }
        }
        return false;
    }
}
