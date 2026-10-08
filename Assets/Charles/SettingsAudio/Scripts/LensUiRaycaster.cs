using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Charles.SettingsAudio
{
    // Matches the lens sampling transform so sliders and buttons stay under the pointer.
    public sealed class LensUiRaycaster : GraphicRaycaster
    {
        public RectTransform displayRect;
        public float distortion = .03f;
        public override void Raycast(PointerEventData data, List<RaycastResult> results)
        {
            if(displayRect==null || !displayRect.gameObject.activeInHierarchy) return;
            Vector2 local;
            if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(displayRect,data.position,null,out local)) return;
            Rect r=displayRect.rect;
            Vector2 uv=new Vector2((local.x-r.xMin)/r.width,(local.y-r.yMin)/r.height);
            if(uv.x<0 || uv.x>1 || uv.y<0 || uv.y>1) return;
            Vector2 dims=new Vector2(1920,1080), centered=Vector2.Scale(uv-new Vector2(.5f,.5f),dims);
            float radius=dims.magnitude*.5f;
            float dist2=centered.sqrMagnitude/(radius*radius);
            Vector2 mapped=centered*(1+distortion*(dist2+dist2*dist2))+dims*.5f;
            Vector2 old=data.position;
            try { data.position=mapped; base.Raycast(data,results); }
            finally { data.position=old; }
        }
    }
}
