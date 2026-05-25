using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleCollision : MonoBehaviour
{
    public GameObject Player;
    public GameObject charModel;

    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        this.gameObject.Getcomponent<BoxCollider>().enabled = false;
        Player.Getcomponent<PlayerMove>().enabled = false;
        charModel.GetComponent<Animator>().Play("Stumble Backwards");
    }
}
