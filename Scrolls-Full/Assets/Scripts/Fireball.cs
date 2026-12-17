using UnityEngine;
public class Fireball:MonoBehaviour {
 public GameManager game;
 void OnTriggerEnter(Collider other){
  if(other.attachedRigidbody==game.mage)return;
  game.Hit(other.attachedRigidbody);gameObject.SetActive(false);
 }
}
