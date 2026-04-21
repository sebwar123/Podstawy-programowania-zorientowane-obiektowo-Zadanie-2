class Product:
    def __init__(self, name: str, price: float):
        self.name = name
        self.price = price


class Inventory:
    def __init__(self):
        self.stock = {}  # {Product: quantity}

    def add_product(self, product: Product, quantity: int):
        if product in self.stock:
            self.stock[product] += quantity
        else:
            self.stock[product] = quantity

    def remove_product(self, product: Product, quantity: int):
        if product in self.stock and self.stock[product] >= quantity:
            self.stock[product] -= quantity
        else:
            raise ValueError(f"Brak wystarczającej ilości produktu {product.name}")

    def check_availability(self, product: Product, quantity: int) -> bool:
        return self.stock.get(product, 0) >= quantity


class ShoppingCart:
    def __init__(self):
        self.products = []

    def add_product(self, product: Product):
        self.products.append(product)

    def remove_product(self, product: Product):
        if product in self.products:
            self.products.remove(product)

    def calculate_total(self):
        return sum(p.price for p in self.products)


class Order:
    def __init__(self, cart: ShoppingCart, inventory: Inventory):
        self.products = list(cart.products)
        self.total = cart.calculate_total()
        self.completed = False

        # sprawdzanie 
        for product in self.products:
            if not inventory.check_availability(product, 1):
                raise ValueError(f"Produkt {product.name} niedostępny!")

        # zmniejszenie 
        for product in self.products:
            inventory.remove_product(product, 1)

        self.completed = True


# test
if __name__ == "__main__":
    
    tshirt = Product("T-shirt", 50.0)
    jeans = Product("Jeans", 150.0)

    inventory = Inventory()
    inventory.add_product(tshirt, 10)
    inventory.add_product(jeans, 5)

    cart = ShoppingCart()
    cart.add_product(tshirt)
    cart.add_product(jeans)
    cart.add_product(tshirt)

    print("Suma koszyka:", cart.calculate_total())

    order = Order(cart, inventory)
    print("Zamówienie zrealizowane:", order.completed)