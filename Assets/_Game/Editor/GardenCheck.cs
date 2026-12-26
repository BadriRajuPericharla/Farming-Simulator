using UnityEditor;
using UnityEngine;
using System.Collections;

// Run only on request. Move the live controller without changing the farm save.
public static class GardenCheck
{
    [MenuItem("Tools/Farm/Check garden gate")]
    static void Check()
    {
        var world=Object.FindAnyObjectByType<ConnectedWorld>();
        var controller=Object.FindAnyObjectByType<CharacterController>();
        if(!Application.isPlaying || !world || !controller)
        {
            Debug.LogWarning("Start MainGame in Play Mode first.");
            return;
        }
        world.StartCoroutine(Walk(controller));
    }

    static IEnumerator Walk(CharacterController player)
    {
        Vector3 origin=player.transform.position;
        try
        {
            Warp(player,-6,0);
            yield return new WaitForSeconds(.65f);
            yield return Cross(player,Vector3.forward);
            bool blocked=player.transform.position.z<1;
            Warp(player,-3,0);
            yield return new WaitForSeconds(.75f);
            yield return Cross(player,Vector3.forward);
            float depth=player.transform.position.z;
            bool entered=depth>1.7f;
            yield return null;
            yield return Cross(player,Vector3.back);
            bool exited=player.transform.position.z<.4f;
            string result=$"Garden check: fence blocked {blocked}, entered {entered} at {depth}, exited {exited}";
            if(blocked && entered && exited)Debug.Log(result);
            else Debug.LogError(result);
        }
        finally
        {
            if(player)
            {
                player.enabled=false;
                player.transform.position=origin;
                player.enabled=true;
            }
        }
    }
    static IEnumerator Cross(CharacterController player,Vector3 direction)
    {
        for(int step=0;step<12;step++)
        {
            player.Move(direction/6);
            yield return null;
        }
    }
    static void Warp(CharacterController player,float x,float z)
    {
        player.enabled=false;
        player.transform.position=new Vector3(x,.15f,z);
        player.enabled=true;
    }
}
