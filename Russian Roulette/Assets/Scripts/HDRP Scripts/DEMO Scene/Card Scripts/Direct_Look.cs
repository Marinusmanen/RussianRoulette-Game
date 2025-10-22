using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class Direct_Look : MonoBehaviour
{
    [SerializeField] private PickupGun pickupGun;
    private PlayableDirector TimelineAnim;

    public void DirectLook_Logic()
    {
        ////Check of het de Player Turn is
        //if (GunMechanism.Instance.Gunstate != GunMechanism.GunState.PlayerTurn)
        //{
        //    Debug.Log("Cannot interact with DirectLook power-up outside of Player Turn.");
        //    return;
        //}
        ////Check of de player de gun al heeft opgepakt
        //if (pickupGun.gunPickedUp == PickupGun.GunPickedUp.Player)
        //{
        //    Debug.Log("Player has already picked up the gun.");
        //    return;
        //}
        


        //Laat de speler de huidige kamer zien
        Debug.Log("DirectLook has been interacted with");

        TimelineAnim = GetComponent<PlayableDirector>();

        // Ensure animators bound to the timeline are enabled
        SetTimelineAnimatorsEnabled(true);

        // Reset and play the timeline from the start
        TimelineAnim.time = 0;
        TimelineAnim.Evaluate(); // optional: evaluate initial state immediately
        TimelineAnim.Play();
    }

    private void SetTimelineAnimatorsEnabled(bool enabled)
    {
        if (TimelineAnim == null) TimelineAnim = GetComponent<PlayableDirector>();
        var timelineAsset = TimelineAnim?.playableAsset as TimelineAsset;
        if (timelineAsset == null) return;

        foreach (var track in timelineAsset.GetOutputTracks())
        {
            // Only consider animation-related tracks if you want, but generic binding check works for all
            var bound = TimelineAnim.GetGenericBinding(track);
            if (bound == null) continue;

            // bound might be a Component (Animator, Transform, etc.) or a GameObject
            GameObject go = null;
            if (bound is GameObject g) go = g;
            else if (bound is Component c) go = c.gameObject;

            if (go == null) continue;

            // If the GameObject itself is inactive and you want the animator to run, activate it:
            // go.SetActive(true);

            var animator = go.GetComponent<Animator>();
            if (animator != null)
            {
                animator.enabled = enabled;
            }
        }
    }
}
