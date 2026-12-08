namespace DolgozatProject
{
    public class Dolgozat
    {
        internal List<int> pontok;

        public Dolgozat()
        {
            pontok = new List<int>();
        }

        public void PontFelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new ArgumentException("A pontszám 0-100 közötti van, -1 ha nem írta meg");
            }
            pontok.Add(x);
        }

        public bool MindenkiMegirta()
        {
            if (pontok.Count == 0)
            {
                return false;
            }
            return !pontok.Contains(-1);
        }

        public int Bukas
        {
            get
            {
                int count = 0;
                foreach (var i in pontok)
                {
                    if (i <= 50)
                    {
                        count++;
                    }
                }
                return count;
            }
        }
        

        public int Elegseges
        {
            get{
                int count = 0;
                foreach (var i in pontok)
                {
                    if (i >= 50 && i <= 60)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public int Kozepes
        {
            get
            {
                int count = 0;
                foreach (var i in pontok)
                {
                    if (i >= 61 && i <= 70)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public int Jo
        {
            get
            {
                int count = 0;
                foreach (var i in pontok)
                {
                    if (i >= 71 && i <= 80)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public int Jeles
        {
            get
            {
                int count = 0;
                foreach (var i in pontok)
                {
                    if (i >= 81)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        public bool Gyanus(int kivalok)
        {
            if (kivalok < 0)
            {
                throw new ArgumentException("A kiváló tanulók száma nem lehet negatív");
            }
            return Jeles > kivalok;
        }

        public bool Ervenytelen
        {
            get
            {
                if (pontok.Count == 0)
                {
                    return false;
                }
                
                int nemIrtak = 0;
                foreach (var p in pontok)
                {
                    if (p == -1)
                    {
                        nemIrtak++;
                    }
                }
                return nemIrtak >= (double)pontok.Count / 2;
            }
        }
    }
}
