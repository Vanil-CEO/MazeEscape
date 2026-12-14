using UnityEngine;

namespace MazeEscape
{
    public sealed class Art
    {
        public Sprite[] Floor { get; } = new Sprite[6];
        public Sprite[] Wall { get; } = new Sprite[6];
        public Sprite Explorer, Key, Door, Trap, Glow, Fog, Heart, FullStar, EmptyStar;

        public Art(VisualLibrary library = null)
        {
            if (library != null)
            {
                Floor = library.Floor; Wall = library.Wall;
                Explorer = library.Explorer; Key = library.Key; Door = library.Door; Trap = library.Trap;
                Glow = library.Glow; Fog = library.Fog; Heart = library.Heart;
                FullStar = library.FullStar; EmptyStar = library.EmptyStar;
                return;
            }
            for (int i=0; i<6; i++)
            {
                Floor[i] = Stone(i,false);
                Wall[i] = Stone(i,true);
            }
            Glow = Draw("Light halo", (x,y) => new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-Vector2.Distance(new Vector2(x,y),new Vector2(.5f,.5f))*2),2)));
            Fog = Draw("Darkness", (x,y) => new Color(.016f,.025f,.045f,Mathf.SmoothStep(0,1,(Vector2.Distance(new Vector2(x,y),new Vector2(.5f,.5f))-.13f)*3.4f)));
            Explorer = ExplorerFrame(0,0,false);
            Key = Draw("Brass key", (x,y) =>
            {
                float ring = Vector2.Distance(new Vector2(x,y),new Vector2(.32f,.55f));
                bool shaft = x>.42f && x<.86f && Mathf.Abs(y-.55f)<.052f;
                bool teeth = (Mathf.Abs(x-.81f)<.043f || Mathf.Abs(x-.67f)<.038f) && y>.37f && y<.55f;
                return (ring>.095f && ring<.185f) || shaft || teeth
                    ? Color.Lerp(Hex(0xa76022),Hex(0xffdb83),Mathf.Clamp01((y-.34f)*3)) : Color.clear;
            });
            Door = Draw("Iron gate", (x,y) =>
            {
                if (x<.07f || x>.93f || y<.06f || y>.94f) return Color.clear;
                float rim = Mathf.Min(x-.07f,.93f-x);
                if (rim<.095f || y>.8f || y<.18f) return Hex(y>.84f || rim<.027f ? 0x517685 : 0x213849);
                if (Ellipse(x,y,.5f,.51f,.095f,.095f)) return Hex(0x9ddfd6);
                if (Mathf.Repeat(x*6,1)<.46f) return Hex(0x476170);
                return Hex(0x0e1b28);
            });
            Trap = Draw("Pressure saw", (x,y) =>
            {
                float r = Vector2.Distance(new Vector2(x,y),new Vector2(.5f,.5f));
                float angle = Mathf.Atan2(y-.5f,x-.5f);
                if (r>.34f+.08f*Mathf.Sin(angle*9+r*21)) return Color.clear;
                if (r<.09f) return Hex(0xffb097);
                if (r<.16f) return Hex(0x692d38);
                return Hex(r>.27f ? 0xca6265 : 0x863d4b);
            });
            Heart = Draw("Heart", (x,y) => Ellipse(x,y,.34f,.64f,.25f,.22f) || Ellipse(x,y,.66f,.64f,.25f,.22f)
                || (y>.12f && y<.66f && Mathf.Abs(x-.5f)<(y-.12f)*.81f) ? Color.white : Color.clear);
            FullStar = Star(true);
            EmptyStar = Star(false);
        }

        public System.Collections.Generic.IEnumerable<Sprite> All()
        {
            foreach (var tile in Floor) yield return tile;
            foreach (var tile in Wall) yield return tile;
            foreach (var item in new[] {Explorer,Key,Door,Trap,Glow,Fog,Heart,FullStar,EmptyStar}) yield return item;
        }

        static Sprite Star(bool filled) => Draw(filled ? "Earned star" : "Empty star", (x,y) =>
        {
            var p = new Vector2(x-.5f,y-.5f);
            float angle = Mathf.Repeat(Mathf.Atan2(p.y,p.x)-Mathf.PI/2,2*Mathf.PI);
            float u = Mathf.PingPong(angle/(Mathf.PI/5),1);
            float outer = .46f;
            float inner = .21f;
            float radius = outer*inner*Mathf.Sin(Mathf.PI/5) /
                (inner*Mathf.Sin((1-u)*Mathf.PI/5)+outer*Mathf.Sin(u*Mathf.PI/5));
            return p.magnitude < radius && (filled || p.magnitude > radius-.045f) ? Color.white : Color.clear;
        });

        public static Sprite ExplorerFrame(int direction,int frame,bool moving)
        {
            float stride = moving ? Mathf.Sin(frame * Mathf.PI / 4) : 0;
            float lift = moving ? Mathf.Abs(stride)*.035f : Mathf.Sin(frame*Mathf.PI/2)*.014f;
            float side = direction == 1 ? .055f : 0;
            bool back = direction == 2;
            return Draw("Explorer "+direction+" "+(moving ? "walk " : "idle ")+frame,(x,y) =>
            {
                float bodyY = y-lift;
                float lean = stride*.033f;
                Color color = Color.clear;
                float footY = direction == 1 ? .17f : .15f;
                if (Ellipse(x,y,.405f+side-stride*.035f,footY+stride*.088f,.087f,.083f))
                    color = Hex(0x463638);
                if (Ellipse(x,y,.587f+side+stride*.025f,footY-stride*.088f,.083f,.083f))
                    color = Hex(0x776051);

                float cloakX = .49f+lean*(1-bodyY);
                float hem = .18f+Mathf.Sin(x*13+stride*1.7f)*.027f;
                float spread = Mathf.Lerp(.258f,.125f,Mathf.InverseLerp(.19f,.58f,bodyY));
                if (bodyY>hem && bodyY<.59f && Mathf.Abs(x-cloakX)<spread)
                {
                    color = Hex(x<cloakX ? 0x27667e : 0x16384d);
                    if (Mathf.Abs(x-cloakX)>spread-.029f || bodyY<hem+.032f) color = Hex(0x4b9ba9);
                    if (Mathf.Abs(x-cloakX)<.083f && !back) color = Hex(0x4b7885);
                }

                float headX = .49f + side + lean*.3f;
                if (Ellipse(x,bodyY,headX,.663f,.228f,.232f))
                {
                    color = Hex(x < headX ? 0x438ea8 : 0x22526b);
                    if (!Ellipse(x,bodyY,headX+.012f,.65f,.185f,.19f))
                        color = Hex(bodyY>.64f ? 0x7abbc5 : 0x367189);
                }
                if (!back && Ellipse(x,bodyY,headX+.04f,.619f,.15f,.137f))
                    color = Hex(0x172e3d);
                if (!back && Ellipse(x,bodyY,headX+.071f,.602f,.106f,.079f))
                    color = Hex(0xd9ab81);
                if (!back && Ellipse(x,bodyY,headX+.108f,.617f,.017f,.021f))
                    color = Hex(0x162532);
                if (back && Ellipse(x,bodyY,headX,.479f,.064f,.035f))
                    color = Hex(0xcf9461);

                float handX = back ? .28f : .76f+side;
                float handY = .405f+stride*.052f;
                if (Ellipse(x,bodyY,handX,handY,.074f,.085f)) color = Hex(0x436677);
                float lanternX = handX+(back ? -.035f : .034f);
                float lanternY = handY-.105f;
                if (Mathf.Abs(x-lanternX)<.068f && Mathf.Abs(bodyY-lanternY)<.091f)
                    color = Hex(0x6a4a37);
                if (Mathf.Abs(x-lanternX)<.045f && Mathf.Abs(bodyY-lanternY)<.059f)
                    color = Hex(bodyY>lanternY ? 0xffe5a7 : 0xf9aa4d);
                return color;
            });
        }

        static Sprite Stone(int index,bool wall) => Draw((wall ? "Basalt " : "Slate ")+index,
            (x,y) => StonePixel(index,wall,x,y));

        static Color StonePixel(int index,bool wall,float x,float y)
        {
            int px = (int)(x*64), py = (int)(y*64);
            float grain = ((px*1117 ^ py*1789 ^ index*2053)%257)/257f;
            if (!wall)
            {
                float rim = Mathf.Min(Mathf.Min(x,1-x),Mathf.Min(y,1-y));
                if (rim<.025f) return Hex(0x101922);
                if (rim<.047f) return Hex(y>.5f ? 0x29424a : 0x1b2a34);
                float score = Mathf.Abs(y-(.24f+x*(index%2==0 ? .35f : .1f)));
                float tone = .80f + index*.04f + grain*.16f;
                if (index%3==0 && x<.41f && score<.022f) tone *= .58f;
                return Color.Lerp(Color.black,Hex(0x324950),Mathf.Min(1,tone));
            }
            if (y<.075f) return Hex(0x1a222d);
            if (y<.24f)
            {
                return Hex((px+index*9)%31<2 ? 0x2b343e : 0x414c59);
            }
            if (y<.30f) return Hex(0xadb4bc);
            if (y>.935f) return Hex(0xc0c8cf);
            if (x<.053f || x>.947f) return Hex(x<.053f ? 0x747a81 : 0x4a555e);
            int row = (py-18)/14;
            int brick = (px+row*14+index*7)%32;
            if ((py-18)%14<2 || brick<2) return Hex(0x4f5c66);
            float toneWall = .72f + grain*.15f + (index%3)*.04f + (y*.08f);
            return Color.Lerp(Color.black,Hex(0xaeb5c0),Mathf.Min(1,toneWall));
        }

        public static Sprite WallEdges(int mask) => Draw("Wall border "+mask,(x,y) =>
        {
            float distance = 1;
            if ((mask&1)!=0) distance = Mathf.Min(distance,x);
            if ((mask&2)!=0) distance = Mathf.Min(distance,1-x);
            if ((mask&4)!=0) distance = Mathf.Min(distance,y);
            if ((mask&8)!=0) distance = Mathf.Min(distance,1-y);
            if (distance<.033f) return new Color(.64f,.77f,.79f,.78f);
            return new Color(.025f,.045f,.06f,.69f*Mathf.Clamp01(1-distance/.20f));
        });

        public static Sprite Junction() => Draw("Brass waystone",(x,y) =>
        {
            float d = Mathf.Abs(x-.5f)+Mathf.Abs(y-.5f);
            if (d>.33f) return Color.clear;
            if (d>.275f || (Mathf.Abs(x-.5f)<.022f && d<.19f)
                        || (Mathf.Abs(y-.5f)<.022f && d<.19f))
                return new Color(.75f,.60f,.37f,.62f);
            return new Color(.105f,.16f,.18f,.64f);
        });

        public static void UpdateStone(Sprite[] floor,Sprite[] wall)
        {
            for (int i=0;i<floor.Length;i++)
            {
                int index = i;
                Paint(floor[i].texture,(x,y) => StonePixel(index,false,x,y));
                Paint(wall[i].texture,(x,y) => StonePixel(index,true,x,y));
            }
        }

        static bool Ellipse(float x,float y,float cx,float cy,float rx,float ry)
            => new Vector2((x-cx)/rx,(y-cy)/ry).sqrMagnitude < 1;
        public static Color Hex(int rgb) => new Color(((rgb>>16)&255)/255f,((rgb>>8)&255)/255f,(rgb&255)/255f);
        static Sprite Draw(string name, System.Func<float,float,Color> shade)
        {
            const int size = 64;
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false)
                { name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            Paint(texture,shade);
            var sprite = Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),size);
            sprite.name = name;
            return sprite;
        }

        static void Paint(Texture2D texture,System.Func<float,float,Color> shade)
        {
            int size = texture.width;
            var pixels = new Color[size*size];
            for (int y=0;y<size;y++)
                for (int x=0;x<size;x++) pixels[y*size+x] = shade((x+.5f)/size,(y+.5f)/size);
            texture.SetPixels(pixels);
            texture.Apply();
        }
    }
}
