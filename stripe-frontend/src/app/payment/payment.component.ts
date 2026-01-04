import { Component } from "@angular/core";
import { HttpClient, HttpHeaders } from "@angular/common/http";
import { FormsModule, ReactiveFormsModule } from "@angular/forms";
import { CommonModule } from "@angular/common";
declare var Stripe: any;

interface Product {
  name: string;
  description: string;
  unitAmount: number; // in cents
  image: string;
}

@Component({
  selector: "app-payment",
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule],
  templateUrl: "./payment.component.html",
  styleUrls: ["./payment.component.css"],
})
export class PaymentComponent {
  apiUrl: string = "https://localhost:7073/api/Payment/CreateCheckoutSession";
  publicKeyUrl: string = "https://localhost:7073/api/Payment/GetPublicKey";
  stripePublicKey: string = "";
  stripe: any;

  product: Product = {
    name: "Classic Watch",
    description: "Elegant wristwatch with leather strap",
    unitAmount: 25000, // $250.00 in cents
    image:
      "https://www.gearpatrol.com/wp-content/uploads/sites/2/2019/07/3-Sub-200-Dollar-Vintage-Dress-Watches-from-a-Venerable-Brand-gear-patrol-lead-full-jpg.webp?crop=16.5,0,67,100&quality=100",
  };

  constructor(private http: HttpClient) {}

  ngOnInit() {
    // Public Key
    this.http.get(this.publicKeyUrl, { responseType: "text" }).subscribe({
      next: (key) => {
        this.stripePublicKey = key;
        this.stripe = Stripe(this.stripePublicKey);
        console.log("Stripe initialized with public key:", key);
      },
      error: (err) => {
        console.error("Failed to fetch Stripe Public Key:", err);
      },
    });
  }

  // Checkout Session
  createCheckoutSession() {
    if (this.product.unitAmount <= 0) {
      alert("Invalid product amount.");
      return;
    }

    const headers = new HttpHeaders({ "Content-Type": "application/json" });

    this.http
      .post(this.apiUrl, this.product, { headers, responseType: "json" })
      .subscribe({
        next: (response: any) => {
          console.log("Session created, redirecting to:", response.url);
          window.location.href = response.url;
        },
        error: (err) => {
          console.error("Error creating checkout session:", err);
          alert("Failed to create checkout session.");
        },
      });
  }
}
