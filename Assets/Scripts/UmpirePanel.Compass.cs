using UnityEngine;

namespace Ironclads
{
    public partial class UmpirePanel
    {
        Texture2D compassDial,compassNeedle;
        GUIStyle compassLetter;
        static bool CompassTriangle(Vector2 p,Vector2 a,Vector2 b,Vector2 c)
        {
            float Cross(Vector2 u,Vector2 v)=>u.x*v.y-u.y*v.x;
            float x=Cross(b-a,p-a),y=Cross(c-b,p-b),z=Cross(a-c,p-c);
            return (x>=0&&y>=0&&z>=0)||(x<=0&&y<=0&&z<=0);
        }
        void BuildCompass()
        {
            const int size=96;var dial=new Color[size*size];var needle=new Color[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++)
            {
                var p=new Vector2(x+.5f,y+.5f);var offset=p-new Vector2(48,48);
                float alpha=Mathf.Clamp01(1.5f-Mathf.Abs(offset.magnitude-40));
                for(int tick=0;tick<8;tick++)
                {
                    var direction=new Vector2(Mathf.Sin(tick*Mathf.PI/4),Mathf.Cos(tick*Mathf.PI/4));
                    float along=Vector2.Dot(offset,direction),across=Mathf.Abs(offset.x*direction.y-offset.y*direction.x);
                    if(along>=33&&along<=39)alpha=Mathf.Max(alpha,Mathf.Clamp01(1.5f-across));
                }
                dial[y*size+x]=new Color(.65f,.77f,.79f,alpha*.85f);
                if(CompassTriangle(p,new Vector2(48,72),new Vector2(39,48),new Vector2(57,48)))
                    needle[y*size+x]=x<48?new Color(1,.20f,.16f):new Color(.73f,.07f,.06f);
                else if(CompassTriangle(p,new Vector2(48,24),new Vector2(39,48),new Vector2(57,48)))
                    needle[y*size+x]=x<48?new Color(.78f,.85f,.87f):new Color(.43f,.54f,.57f);
            }
            Texture2D Texture(string name,Color[] pixels)
            {
                var texture=new Texture2D(size,size,TextureFormat.RGBA32,false){name=name,filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,hideFlags=HideFlags.HideAndDontSave};
                texture.SetPixels(pixels);texture.Apply();return texture;
            }
            compassDial=Texture("Header compass dial",dial);compassNeedle=Texture("Red true-north needle",needle);
            compassLetter=new GUIStyle(small){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,fontSize=10,wordWrap=false,normal={textColor=Color.white},padding=new RectOffset()};
        }
        void PantCompass(Rect rect)
        {
            if(compassDial==null)BuildCompass();
            bool enabled=GUI.enabled;GUI.enabled=true;
            if(GUI.Button(rect,new GUIContent("","Orient view north; retain location, zoom and tilt"),button))scene.OrientNorth();
            GUI.enabled=enabled;
            GUI.DrawTexture(rect,compassDial);
            float angle=scene.NorthScreenAngle;Matrix4x4 matrix=GUI.matrix;
            GUIUtility.RotateAroundPivot(angle,rect.center);GUI.DrawTexture(rect,compassNeedle);GUI.matrix=matrix;
            float radians=angle*Mathf.Deg2Rad;
            var north=rect.center+new Vector2(Mathf.Sin(radians),-Mathf.Cos(radians))*19.5f;
            GUI.Label(new Rect(north.x-6,north.y-6,12,12),"N",compassLetter);
        }
        void OnDestroy()
        {
            foreach(var texture in new[]{compassDial,compassNeedle})if(texture!=null){if(Application.isPlaying)Destroy(texture);else DestroyImmediate(texture);}
        }
    }
}
