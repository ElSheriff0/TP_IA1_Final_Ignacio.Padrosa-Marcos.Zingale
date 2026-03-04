using Unity.VisualScripting;
using UnityEngine;
public enum MouseButton
{
    Left = 0,
    Right = 1,
    Middle = 2
}

public class LiderInput 
{
    
    public delegate void OnMouseClick(Vector3 position);
    public event OnMouseClick MouseClicked;
    
    private LayerMask _groundLayer;
    private MouseButton _mouseButton;
    public LiderInput(MouseButton mouseButton,LayerMask groundLayer)
    {
        _mouseButton = mouseButton;
        _groundLayer = groundLayer;
    }
    public void Inputs()
    {
        ClickInput(_mouseButton);
    }

    private void ClickInput(MouseButton mouseButton)
    {
        if(Input.GetMouseButtonDown((int)mouseButton))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, _groundLayer))
            {
                if(hit.point != null) MouseClicked?.Invoke(hit.point); 
            }
        }
    }
}