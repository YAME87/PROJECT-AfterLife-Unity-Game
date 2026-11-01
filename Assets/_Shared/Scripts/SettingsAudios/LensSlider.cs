using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Charles.SettingsAudio
{
    public sealed class LensSlider : Slider
    {
        public RectTransform displayRect;
        private Vector2 Map(Vector2 screen)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(displayRect,screen,null,out local);
            Rect r=displayRect.rect;
            Vector2 dims=new Vector2(1920,1080);
            Vector2 p=new Vector2((local.x-r.xMin)/r.width-.5f,(local.y-r.yMin)/r.height-.5f);
            p=Vector2.Scale(p,dims);
            float d=p.sqrMagnitude/(dims.sqrMagnitude*.25f);
            return p*(1+.03f*(d+d*d))+dims*.5f;
        }
        public override void OnPointerDown(PointerEventData data)
        {
            Vector2 old=data.position;
            try {data.position=Map(old);base.OnPointerDown(data);} finally {data.position=old;}
        }
        public override void OnDrag(PointerEventData data)
        {
            Vector2 old=data.position;
            try {data.position=Map(old);base.OnDrag(data);} finally {data.position=old;}
        }
    }
}
