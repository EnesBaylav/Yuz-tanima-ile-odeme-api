using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Face : Entity<Guid>
{
    public Guid RealPersonId { get; set; }
    public byte[] FaceEncoding { get; set; }
    public byte[] FaceImage { get; set; }
    public Guid CardId { get; set; }
    public RealPerson RealPerson { get; set; }
    public Card Card { get; set; }
}

