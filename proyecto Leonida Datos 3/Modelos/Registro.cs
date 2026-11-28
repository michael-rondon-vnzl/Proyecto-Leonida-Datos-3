namespace ProyectoLeonida.Modelos
{
    public class Registro
    {
        public int Id { get; set; }
        public int Canal { get; set; }
        public string Operacion { get; set; }
        public string Payload { get; set; }

        public Registro()
        {
            Id = 0;
            Canal = 0;
            Operacion = "";
            Payload = "";
        }

        public Registro(int id, int canal, string operacion, string payload)
        {
            Id = id;
            Canal = canal;
            Operacion = operacion;
            Payload = payload;
        }

        public string Resumen
        {
            get
            {
                string payloadCorto = Payload ?? "";
                if (payloadCorto.Length > 50)
                    payloadCorto = payloadCorto.Substring(0, 50) + "...";
                return $"({Id})[{Canal}]<{Operacion}>{{{payloadCorto}}}";
            }
        }

        public static string VistaPrevia(string linea, int maxChars = 80)
        {
            if (string.IsNullOrEmpty(linea)) return "";
            if (linea.Length <= maxChars) return linea;
            return linea.Substring(0, maxChars) + $"... ({linea.Length} chars)";
        }

        public override string ToString()
        {
            return $"ID={Id} | Canal={Canal} | Op={Operacion} | Payload=[{(Payload?.Length ?? 0)} chars]";
        }
    }
}
