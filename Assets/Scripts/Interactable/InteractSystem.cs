using UnityEngine;
using UnityEngine.UI;
public class InteractSystem : MonoBehaviour
{
    public float interactDistance = 3f;
    public KeyCode interactButton = KeyCode.E;
    public LayerMask interactableLayers = ~0;

    public GameObject promptUI;   // Нажми E
    public Image progressBar;    // шкала удержания

    IInteractable _currentTarget;
    float _holdTimer = 0f;
    float releaseSpeedMultiplier = 0.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _currentTarget = FindNearestInteractable();

        if (_currentTarget == null)
        {
            ResetUI();
            return;
        }

        if (promptUI != null) promptUI.SetActive(true);

        float duration = _currentTarget.InteractionDuration;

        if (Input.GetKey(interactButton))
        {
            if (duration <= 0f)
            {
                if (Input.GetKeyDown(interactButton))
                {
                    _currentTarget.OnInteractComplete(gameObject);
                    ResetUI();
                }
                return;
            }


            _holdTimer += Time.deltaTime;

            if (progressBar != null)
            {
                progressBar.gameObject.SetActive(true);
                progressBar.fillAmount = Mathf.Clamp01(_holdTimer / duration);
            }

            if (_holdTimer >= duration)
            {
                _currentTarget.OnInteractComplete(gameObject);
                ResetUI();
            }
        }
        else
        {
            _holdTimer = 0f;
            if (progressBar != null)
            {
                progressBar.fillAmount = 0f;
                progressBar.gameObject.SetActive(false);
            }
        }
    }

    private IInteractable FindNearestInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position, interactDistance, interactableLayers); //Поиск ближайшего объекта

        IInteractable nearest = null;
        float bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            var interactable = hit.GetComponent<IInteractable>();
            if (interactable == null) continue;
            if (!interactable.CanInteract()) continue;

            float dist = Vector3.Distance(transform.position, interactable.GetTransform().position);
            if (dist < bestDist)
            {
                bestDist = dist;
                nearest = interactable;
            }
        }
        return nearest;
    }

    private void ResetUI()
    {
        if (promptUI != null) promptUI.SetActive(false);
        if (progressBar != null)
        {
            progressBar.fillAmount = 0f;
            progressBar.gameObject.SetActive(false);
        }
        _holdTimer = 0f;
    }
}
