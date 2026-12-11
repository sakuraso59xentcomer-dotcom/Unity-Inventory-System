using System.Collections.Generic;
using UnityEngine;

public interface IInteractable
{
    public void OnFocus();
    public void OffFocus();
    public void Interaction();
}

public class InteractionTarget : MonoBehaviour
{
    [SerializeField] private List<Collider2D> hits = new List<Collider2D>();
    [SerializeField] private float radius;
    [SerializeField] private LayerMask searchLayer;
    private ContactFilter2D _contactFilter;
    private IInteractable _current;
    private float _minDistance;

    private void Awake()
    {
        _contactFilter.SetLayerMask(searchLayer);
        _contactFilter.useTriggers = true;
    }

    private void Update()
    {
        IInteractable nearest = Search();
        if (nearest != _current)
        {
            _current?.OffFocus();
            _current = nearest;
            _current?.OnFocus();
        }

        if (_current != null && Input.GetKeyDown(KeyCode.E)) _current.Interaction();
    }

    private IInteractable Search()
    {
        int count = Physics2D.OverlapCircle(transform.position, radius, _contactFilter, hits);
        IInteractable best = null;
        _minDistance = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            var interactable = hits[i].GetComponentInParent<IInteractable>();
            float distance = ((Vector2)transform.position - (Vector2)hits[i].transform.position).sqrMagnitude;
            if (distance < _minDistance)
            {
                _minDistance = distance;
                best = interactable;
            }
        }

        return best;
    }
}