using SqlTraining.Application.Common;
using SqlTraining.Domain;
using SqlTraining.Domain.Identifiers;

namespace SqlTraining.Application.SqlTrening;

public interface IMetaAttributeRepository : IBaseRepository<MetaAttribute, MetaAttributeId>;
