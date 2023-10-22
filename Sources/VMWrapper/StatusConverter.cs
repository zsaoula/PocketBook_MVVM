using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VMWrapper
{
    public class StatusConverter
    {
        public static string ModelToString(Status status)
        {
            switch (status)
            {
                case Status.Unknown:
                    return "Inconnu";
                case Status.Finished:
                    return "Terminé";
                case Status.Reading:
                    return "Lu";
                case Status.NotRead:
                    return "Pas lu";
                case Status.ToBeRead:
                    return "A lire";
                default:
                    return "Inconnu";
            }
        }
        public static Status StringToModel(string status)
        {
            switch (status)
            {
                case "Inconnu":
                    return Status.Unknown;
                case "Terminé":
                    return Status.Finished;
                case "Lu":
                    return Status.Reading;
                case "Pas lu":
                    return Status.NotRead;
                case "A lire":
                    return Status.ToBeRead;
                default:
                    return Status.Unknown;
            }
        }
    }
}
