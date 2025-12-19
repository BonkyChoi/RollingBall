using UnityEngine;
using UnityEngine.SceneManagement;

public class Respawn : MonoBehaviour
{
   private void OnTriggerEnter(Collider other)
   {
      if (other.gameObject.CompareTag("OffLimits"))
      {
         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
      }

      if (other.gameObject.CompareTag("FinalGoal"))
      {
         SceneManager.LoadScene("FinalMenu");
      }
   }
}
