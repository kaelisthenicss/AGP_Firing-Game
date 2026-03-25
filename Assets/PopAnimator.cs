using UnityEngine;

public class PopAnimator : MonoBehaviour
{
    public void TriggerPopAnimation()
    {
        StopAllCoroutines();
        StartCoroutine(Pop());
    }

    private System.Collections.IEnumerator Pop()
    {
        Vector3 originalScale = transform.localScale;
        transform.localScale = originalScale * 1.2f;
        yield return new WaitForSeconds(0.1f);
        transform.localScale = originalScale;
    }
}
