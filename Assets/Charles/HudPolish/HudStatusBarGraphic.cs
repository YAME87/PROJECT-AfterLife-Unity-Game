using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace Charles.UI {
[RequireComponent(typeof(CanvasRenderer))]
public sealed class HudStatusBarGraphic : MaskableGraphic {
 [SerializeField,Range(0,1)] float progress=.72f;
 public float Progress { get=>progress; set {progress=Mathf.Clamp01(value);SetVerticesDirty();} }
 protected override void OnPopulateMesh(VertexHelper vh) {
  vh.Clear(); var r=rectTransform.rect; float radius=r.height*.5f;
  var outline=new List<Vector2>();
  for(int i=0;i<=40;i++){float a=(-90+i*180f/40)*Mathf.Deg2Rad;outline.Add(new Vector2(r.xMax-radius+Mathf.Cos(a)*radius,r.center.y+Mathf.Sin(a)*radius));}
  for(int i=0;i<=40;i++){float a=(90+i*180f/40)*Mathf.Deg2Rad;outline.Add(new Vector2(r.xMin+radius+Mathf.Cos(a)*radius,r.center.y+Mathf.Sin(a)*radius));}
  float split=Mathf.Lerp(r.xMin,r.xMax,progress);
  Add(vh,Clip(outline,split,true),new Color32(149,248,255,255));
  Add(vh,Clip(outline,split,false),new Color32(64,212,64,255));
 }
 static List<Vector2> Clip(List<Vector2> src,float x,bool left) {
  var dst=new List<Vector2>(); var a=src[src.Count-1]; bool ain=left?a.x<=x:a.x>=x;
  foreach(var b in src){bool bin=left?b.x<=x:b.x>=x;if(ain!=bin)dst.Add(Vector2.Lerp(a,b,(x-a.x)/(b.x-a.x)));if(bin)dst.Add(b);a=b;ain=bin;}return dst;
 }
 static void Add(VertexHelper vh,List<Vector2> pts,Color32 color) {
  if(pts.Count<3)return;int start=vh.currentVertCount;
  foreach(var p in pts)vh.AddVert(p,color,Vector2.zero);
  for(int i=1;i<pts.Count-1;i++)vh.AddTriangle(start,start+i+1,start+i);
 }
}
}