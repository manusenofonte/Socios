import { Component, ViewChild, ElementRef, ChangeDetectorRef } from '@angular/core'; // <--- Agregamos ChangeDetectorRef
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  @ViewChild('scrollMe') private myScrollContainer!: ElementRef;

  pregunta: string = '';
  cargando: boolean = false;
  historial: any[] = [
    { texto: '¡Hola! Soy el asistente oficial del CAI Dolores. ¿En qué te puedo ayudar hoy?', esBot: true }
  ];

  // Agregamos 'cdr' al constructor
  constructor(private http: HttpClient, private cdr: ChangeDetectorRef) { }

  enviarPregunta() {
    if (!this.pregunta.trim() || this.cargando) return;

    const consulta = this.pregunta;
    this.historial = [...this.historial, { texto: consulta, esBot: false }];
    this.pregunta = '';
    this.cargando = true;

    // Forzamos actualización para que aparezca el "Escribiendo..."
    this.cdr.detectChanges();
    this.scrollToBottom();

    const url = `https://localhost:7022/api/faq/ask?question=${encodeURIComponent(consulta)}`;

    this.http.get<any>(url).subscribe({
      next: (res) => {
        console.log("Datos recibidos del backend:", res);

        const respuestaFinal = res && res.answer ? res.answer : "No pude entender la respuesta.";

        // Actualizamos la lista
        this.historial = [...this.historial, { texto: respuestaFinal, esBot: true }];

        // Apagamos el spinner
        this.cargando = false;

        // EL TRUCO: Le decimos a Angular "¡Hey, despertate! Actualizá la pantalla"
        this.cdr.detectChanges();

        this.scrollToBottom();
      },
      error: (err) => {
        console.error("Error de red:", err);
        this.historial = [...this.historial, { texto: "Error de conexión con el club.", esBot: true }];
        this.cargando = false;
        this.cdr.detectChanges();
        this.scrollToBottom();
      }
    });
  }

  scrollToBottom(): void {
    setTimeout(() => {
      try {
        if (this.myScrollContainer) {
          this.myScrollContainer.nativeElement.scrollTop = this.myScrollContainer.nativeElement.scrollHeight;
        }
      } catch (err) { }
    }, 100);
  }
}
