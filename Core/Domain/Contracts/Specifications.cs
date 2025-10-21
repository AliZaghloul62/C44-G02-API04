using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Contracts
{
    public abstract class Specifications<T> where T : class
    {
        protected Specifications(Expression<Func<T,bool>>? critera) 
        {
            Critera = critera;
        }

        //where(p=>p.id==id)=>where condition
        public Expression<Func<T, bool>>? Critera { get; private set; }
        //Include(p=>p.productType).include(p=>p.ProductBrand)=>List of includes
        public List<Expression<Func<T, object>>> IncludeExperssion { get; private set; } = new();

        #region For filteration And Sorting
        public Expression<Func<T, object>> OrderBy { get; private set; }
        public Expression<Func<T, object>> OrderByDescending { get; private set; }


        #endregion

        #region For Paginations
        public int skip { get; set; }
        public int take { get; set; }

        public bool IsPaginated { get; set; }

        public string?Search {  get; set; }

        #endregion
        protected void AddInclude(Expression<Func<T,object>>expression)
            =>IncludeExperssion.Add(expression);

        protected void SetOrderBy(Expression<Func<T,object>> expression)
            =>OrderBy=expression;
        protected void SetOrderByDescending(Expression<Func<T, object>> expression)
        => OrderByDescending = expression;

        protected void ApplyPagination(int PageIndex, int PageSize) 
        {
            IsPaginated = true;
            take = PageSize;
            skip= (PageIndex-1)*PageSize;
        }
    }
}
