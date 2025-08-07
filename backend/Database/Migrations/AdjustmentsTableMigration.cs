package backend.Database.Migrations;

import org.springframework.boot.CommandLineRunner;
import org.springframework.context.annotation.Bean;
import org.springframework.context.annotation.Configuration;
import org.springframework.data.jpa.repository.config.EnableJpaRepositories;

import javax.persistence.*;
import javax.validation.constraints.NotNull;
import java.util.List;

@Configuration
@EnableJpaRepositories
public class AdjustmentsTableMigration {

    @Entity
    @Table(name = "Adjustments")
    public static class Adjustment {
        @Id
        @GeneratedValue(strategy = GenerationType.IDENTITY)
        private Long id;

        @NotNull
        @Column(nullable = false)
        private String motif;

        @NotNull
        @Column(nullable = false)
        private String sens;

        @NotNull
        @Column(nullable = false)
        private Boolean actif;

        public Adjustment() {}

        public Adjustment(Long id, String motif, String sens, Boolean actif) {
            this.id = id;
            this.motif = motif;
            this.sens = sens;
            this.actif = actif;
        }

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getMotif() {
            return motif;
        }

        public void setMotif(String motif) {
            this.motif = motif;
        }

        public String getSens() {
            return sens;
        }

        public void setSens(String sens) {
            this.sens = sens;
        }

        public Boolean getActif() {
            return actif;
        }

        public void setActif(Boolean actif) {
            this.actif = actif;
        }
    }

    @Entity
    @Table(name = "CashDesks")
    public static class CashDesk {
        @Id
        @GeneratedValue(strategy = GenerationType.IDENTITY)
        private Long id;

        @NotNull
        @Column(nullable = false)
        private String name;

        @NotNull
        @Column(nullable = false)
        private String status;

        public CashDesk() {}

        public CashDesk(Long id, String name, String status) {
            this.id = id;
            this.name = name;
            this.status = status;
        }

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }
    }

    @Entity
    @Table(name = "Terminals")
    public static class Terminal {
        @Id
        @GeneratedValue(strategy = GenerationType.IDENTITY)
        private Long id;

        @NotNull
        @Column(nullable = false)
        private String name;

        @NotNull
        @Column(nullable = false)
        private String status;

        public Terminal() {}

        public Terminal(Long id, String name, String status) {
            this.id = id;
            this.name = name;
            this.status = status;
        }

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }
    }

    @Entity
    @Table(name = "Slots")
    public static class Slot {
        @Id
        @GeneratedValue(strategy = GenerationType.IDENTITY)
        private Long id;

        @NotNull
        @Column(nullable = false)
        private String name;

        @NotNull
        @Column(nullable = false)
        private String status;

        public Slot() {}

        public Slot(Long id, String name, String status) {
            this.id = id;
            this.name = name;
            this.status = status;
        }

        public Long getId() {
            return id;
        }

        public void setId(Long id) {
            this.id = id;
        }

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
        }

        public String getStatus() {
            return status;
        }

        public void setStatus(String status) {
            this.status = status;
        }
    }

    @Bean
    public CommandLineRunner seedDatabase(EntityManager entityManager) {
        return args -> {
            try {
                entityManager.getTransaction().begin();

                entityManager.persist(new Adjustment(null, "Motif1", "Sens1", true));
                entityManager.persist(new Adjustment(null, "Motif2", "Sens2", false));

                entityManager.persist(new CashDesk(null, "CashDesk1", "Active"));
                entityManager.persist(new CashDesk(null, "CashDesk2", "Inactive"));

                entityManager.persist(new Terminal(null, "Terminal1", "Active"));
                entityManager.persist(new Terminal(null, "Terminal2", "Inactive"));

                entityManager.persist(new Slot(null, "Slot1", "Available"));
                entityManager.persist(new Slot(null, "Slot2", "Unavailable"));

                entityManager.getTransaction().commit();
            } catch (Exception e) {
                if (entityManager.getTransaction().isActive()) {
                    entityManager.getTransaction().rollback();
                }
                throw e;
            }
        };
    }
}