using UnityEngine;
using UnityEngine.UI;

public class InteractSystem : MonoBehaviour
{
    public float interactDistance = 3f;
    public KeyCode interactButton = KeyCode.E;
    public LayerMask interactableLayers = ~0;

    public GameObject promptUI;   // Нажми E
    public Image progressBar;    // шкала удержания

    public string symbiosTag = "Symbiosis";

    IInteractable _currentTarget;
    float _holdTimer = 0f;


    private IInteractable _latestTarget;
    private bool isStartedSymbios = false;

    void Update()
    {
        _currentTarget = FindNearestInteractable();

        if (_currentTarget == null)
        {
            if (isStartedSymbios)
            {
                StopSymbiosAudio();
            }
            ResetUI();
            return;
        }

        if (promptUI != null) promptUI.SetActive(true);

        float duration = _currentTarget.InteractionDuration;

        if (Input.GetKey(interactButton))
        {
            _latestTarget = _currentTarget;
            if (!isStartedSymbios && IsTargetSymbios())
            {
                isStartedSymbios = true;
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.StartSymbiosis(_latestTarget.GetTransform().gameObject);
                }
            }

            if (duration <= 0f)
            {
                if (Input.GetKeyDown(interactButton))
                {
                    _currentTarget.OnInteractComplete(gameObject);

                    if (isStartedSymbios) StopSymbiosAudio();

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

                if (isStartedSymbios) StopSymbiosAudio(); 

                ResetUI();
            }
        }
        else
        {
            if (isStartedSymbios)
            {
                StopSymbiosAudio();
            }

            _holdTimer = 0f;
            if (progressBar != null)
            {
                progressBar.fillAmount = 0f;
                progressBar.gameObject.SetActive(false);
            }
        }
    }

    private bool IsTargetSymbios()
    {
        if (_currentTarget == null) return false;

        Transform targetTransform = _currentTarget.GetTransform();
        return targetTransform != null && targetTransform.CompareTag(symbiosTag);
    }

    private void StopSymbiosAudio()
    {
        isStartedSymbios = false;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.StopSymbiosis(_latestTarget.GetTransform().gameObject);
        }
    }

    private IInteractable FindNearestInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, interactDistance, interactableLayers);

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
