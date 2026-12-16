using CafeFlow.Business.Patterns.FactoryMethod.Context;
using CafeFlow.Entities.Concrete;
using CafeFlow.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafeFlow.Business.Patterns.FactoryMethod.Abstract
{
    public abstract class OrderFactory : IOrderFactory
    {
        public abstract OrderType OrderType { get; }

        public abstract Order CreateOrder(
            OrderCreationContext context);

        protected Order CreateBaseOrder(
            OrderCreationContext context)
        {
            var order = new Order
            {
                OrderNumber = context.OrderNumber,
                OrderType = this.OrderType,
                OrderStatus = OrderStatus.Received,
                OrderDate = DateTime.UtcNow,

                CustomerId = context.CustomerId,

                SubTotal = context.ValidatedCart.SubTotal,
                DeliveryFee = context.ValidatedCart.DeliveryFee,
                TotalPrice = context.ValidatedCart.TotalPrice,

                Note = context.OrderRequest.Note?.Trim()
            };

            foreach (var item in context.ValidatedCart.Items)
            {
                var orderDetail = new OrderDetail
                {
                    ProductId = item.ProductId,
                    ProductSizeId = item.ProductSizeId,

                    ProductName = item.ProductName,
                    SizeType = (ProductSizeType)item.SizeType,

                    Quantity = item.Quantity,

                    BasePrice = item.BasePrice,
                    SizeAdditionalPrice = item.SizeAdditionalPrice,
                    OptionsTotalPrice = item.OptionsTotalPrice,

                    UnitPrice = item.UnitPrice,
                    LineTotal = item.LineTotal,

                    Note = item.Note
                };

                foreach (var option in item.Options)
                {
                    var detailOption = new OrderDetailOption
                    {
                        ProductOptionId = option.ProductOptionId,
                        OptionName = option.OptionName,
                        OptionType =
                            (ProductOptionType)option.OptionType,

                        AdditionalPrice = option.AdditionalPrice
                    };

                    orderDetail.OrderDetailOptions.Add(detailOption);
                }

                order.OrderDetails.Add(orderDetail);
            }

            order.OrderStatusHistories.Add(
                new OrderStatusHistory
                {
                    OldStatus = null,
                    NewStatus = OrderStatus.Received,
                    Description = "Sipariş oluşturuldu."
                });

            return order;
        }
    }
}
